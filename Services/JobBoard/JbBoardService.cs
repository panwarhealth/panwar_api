using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Models.Enums;
using Panwar.Api.Services.Timesheets;

namespace Panwar.Api.Services.JobBoard;

public interface IJbBoardService
{
    Task<JbBoardDto> GetAsync(JbViewer viewer, CancellationToken cancellationToken = default);
    Task SetLookAsync(JbViewer viewer, JbLook look, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<JbTileDto>> SearchAsync(JbViewer viewer, string query, CancellationToken cancellationToken = default);
}

public class JbBoardService : IJbBoardService
{
    private const int MaxSearch = 200;

    private readonly AppDbContext _context;
    private readonly IJbPeopleService _people;

    public JbBoardService(AppDbContext context, IJbPeopleService people)
    {
        _context = context;
        _people = people;
    }

    public async Task<JbBoardDto> GetAsync(JbViewer viewer, CancellationToken cancellationToken = default)
    {
        var lists = await _context.JbLists.AsNoTracking()
            .Where(l => !l.Archived)
            .OrderBy(l => l.SortOrder)
            .Select(l => new JbListDto(l.Id, l.Name, l.PersonId, l.SortOrder))
            .ToListAsync(cancellationToken);

        var cards = await JbTiles.Query(
                _context.JbCards.AsNoTracking().Where(c => !c.Archived && !c.IsTemplate && !c.List.Archived).VisibleTo(viewer),
                TsCalendar.Today)
            .ToListAsync(cancellationToken);

        var look = await _context.JbPersonSettings.AsNoTracking()
            .Where(s => s.PersonId == viewer.PersonId)
            .Select(s => (JbLook?)s.Look)
            .FirstOrDefaultAsync(cancellationToken) ?? JbLook.Colour;

        return new JbBoardDto(viewer.PersonId, viewer.IsAdmin, look, lists,
            cards.OrderBy(c => c.SortOrder).ToList(), await _people.ListAsync(cancellationToken),
            (await JbHolidays.DatesAsync(_context, cancellationToken)).Order().ToList());
    }

    public async Task<IReadOnlyList<JbTileDto>> SearchAsync(JbViewer viewer, string query, CancellationToken cancellationToken = default)
    {
        var text = query.Trim().ToLower();
        if (text.Length == 0) return [];
        var matches = _context.JbCards.AsNoTracking()
            .Where(c => !c.IsTemplate)
            .VisibleTo(viewer)
            .Where(c => (c.Code != null && c.Code.ToLower().Contains(text)) || c.Title.ToLower().Contains(text)
                || c.Tags.Any(t => t.Tag.Name.ToLower() == text));
        return await JbTiles.Query(matches.OrderBy(c => c.Archived).ThenByDescending(c => c.UpdatedAt).Take(MaxSearch), TsCalendar.Today)
            .ToListAsync(cancellationToken);
    }

    public async Task SetLookAsync(JbViewer viewer, JbLook look, CancellationToken cancellationToken = default)
    {
        var setting = await _context.JbPersonSettings.FirstOrDefaultAsync(s => s.PersonId == viewer.PersonId, cancellationToken);
        if (setting is null) _context.JbPersonSettings.Add(setting = new JbPersonSetting { PersonId = viewer.PersonId });
        setting.Look = look;
        await _context.SaveChangesAsync(cancellationToken);
    }
}

public static class JbTiles
{
    public static IQueryable<JbTileDto> Query(IQueryable<JbCard> cards, DateOnly today)
        => cards.Select(c => new JbTileDto(
            c.Id,
            c.ListId,
            c.SortOrder,
            c.Code,
            c.Title,
            c.Job != null
                ? new JbClientDto(c.Job.Client.Id, c.Job.Client.Name, c.Job.Client.Color, c.Job.Client.LogoUrl)
                : c.Client != null ? new JbClientDto(c.Client.Id, c.Client.Name, c.Client.Color, c.Client.LogoUrl) : null,
            c.IsPrivate,
            c.Steps.Count(),
            c.Steps.Count(s => s.DoneAt != null),
            c.Steps.Count(s => s.DoneAt == null && s.DueDate < today),
            c.Steps.Where(s => s.DoneAt == null).Min(s => s.DueDate),
            c.Comments.Count(),
            c.Steps.Where(s => s.DoneAt == null && s.PersonId != null).Select(s => s.PersonId!.Value).Distinct().ToList(),
            c.Tags.Select(t => t.Tag.Name).OrderBy(n => n).ToList(),
            c.Mirrors.Select(m => m.ListId).ToList(),
            c.Archived));
}
