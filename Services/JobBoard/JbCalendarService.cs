using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Services.Timesheets;

namespace Panwar.Api.Services.JobBoard;

public interface IJbCalendarService
{
    Task<IReadOnlyList<JbCalendarItemDto>> RangeAsync(JbViewer viewer, DateOnly from, DateOnly to, IReadOnlyCollection<Guid> people, CancellationToken cancellationToken = default);
    Task<string> FeedTokenAsync(JbViewer viewer, CancellationToken cancellationToken = default);
    Task<string?> IcsAsync(string token, CancellationToken cancellationToken = default);
}

public class JbCalendarService : IJbCalendarService
{
    private const int MaxRangeDays = 62;
    private const int FeedDaysBack = 60;
    private const int FeedDaysAhead = 730;

    private readonly AppDbContext _context;
    private readonly IJbPeopleService _people;

    public JbCalendarService(AppDbContext context, IJbPeopleService people)
    {
        _context = context;
        _people = people;
    }

    public async Task<IReadOnlyList<JbCalendarItemDto>> RangeAsync(JbViewer viewer, DateOnly from, DateOnly to, IReadOnlyCollection<Guid> people,
        CancellationToken cancellationToken = default)
    {
        if (to < from || to.DayNumber - from.DayNumber > MaxRangeDays) throw new JbValidationException("Pick a range of up to two months");
        var cards = _context.JbCards.Where(c => !c.Archived && !c.IsTemplate).VisibleTo(viewer).Select(c => c.Id);
        var steps = _context.JbSteps.AsNoTracking().Where(s => s.DueDate >= from && s.DueDate <= to && cards.Contains(s.CardId));
        if (people.Count > 0) steps = steps.Where(s => s.PersonId != null && people.Contains(s.PersonId.Value));

        return await steps
            .OrderBy(s => s.DueDate).ThenBy(s => s.Card.Code).ThenBy(s => s.SortOrder)
            .Select(s => new JbCalendarItemDto(s.Id, s.Text, s.DueDate!.Value, s.DoneAt != null, s.PersonId, s.CardId, s.Card.Code,
                s.Card.Job != null
                    ? new JbClientDto(s.Card.Job.Client.Id, s.Card.Job.Client.Name, s.Card.Job.Client.Color, s.Card.Job.Client.LogoUrl)
                    : s.Card.Client != null ? new JbClientDto(s.Card.Client.Id, s.Card.Client.Name, s.Card.Client.Color, s.Card.Client.LogoUrl) : null))
            .ToListAsync(cancellationToken);
    }

    public async Task<string> FeedTokenAsync(JbViewer viewer, CancellationToken cancellationToken = default)
    {
        var setting = await _context.JbPersonSettings.FirstOrDefaultAsync(s => s.PersonId == viewer.PersonId, cancellationToken);
        if (setting is null) _context.JbPersonSettings.Add(setting = new JbPersonSetting { PersonId = viewer.PersonId });
        if (setting.CalendarToken is null)
        {
            setting.CalendarToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(24)).ToLowerInvariant();
            await _context.SaveChangesAsync(cancellationToken);
        }
        return setting.CalendarToken;
    }

    public async Task<string?> IcsAsync(string token, CancellationToken cancellationToken = default)
    {
        var person = await _context.JbPersonSettings.AsNoTracking()
            .Where(s => s.CalendarToken == token)
            .Join(_context.TsPeople, s => s.PersonId, p => p.Id, (s, p) => p)
            .FirstOrDefaultAsync(cancellationToken);
        if (person is null || !(await _people.AudienceAsync(cancellationToken)).TryGetValue(person.Id, out var isAdmin)) return null;

        var viewer = new JbViewer(person.Id, TsNames.Full(person), isAdmin);
        var today = TsCalendar.Today;
        var cards = _context.JbCards.Where(c => !c.Archived && !c.IsTemplate).VisibleTo(viewer).Select(c => c.Id);
        var steps = await _context.JbSteps.AsNoTracking()
            .Where(s => s.PersonId == person.Id && s.DueDate >= today.AddDays(-FeedDaysBack) && s.DueDate <= today.AddDays(FeedDaysAhead)
                && cards.Contains(s.CardId))
            .OrderBy(s => s.DueDate)
            .Select(s => new { s.Id, s.Text, s.DueDate, s.DoneAt, s.Card.Code, s.Card.Title, s.Card.UpdatedAt })
            .ToListAsync(cancellationToken);

        var ics = new IcsWriter("-//Panwar Health//Job Board//EN", $"Job board - {TsNames.Full(person)}");
        foreach (var s in steps)
        {
            var card = string.IsNullOrEmpty(s.Code) ? s.Title : $"{s.Code} | {s.Title}";
            ics.AllDayEvent($"{s.Id}@board.panwarhealth.com.au", s.UpdatedAt, s.DueDate!.Value, s.DueDate.Value,
                (s.DoneAt is null ? "" : "Done: ") + $"{s.Text} ({s.Code ?? s.Title})", card);
        }
        return ics.ToString();
    }
}
