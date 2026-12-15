using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Services.Timesheets;

namespace Panwar.Api.Services.JobBoard;

public interface IJbMeService
{
    Task<JbMeDto> GetAsync(JbViewer viewer, CancellationToken cancellationToken = default);
}

public class JbMeService : IJbMeService
{
    private readonly AppDbContext _context;

    public JbMeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<JbMeDto> GetAsync(JbViewer viewer, CancellationToken cancellationToken = default)
    {
        var today = TsCalendar.Today;
        var weekEnd = TsCalendar.WeekStart(today).AddDays(6);
        var me = viewer.PersonId;
        var cards = _context.JbCards.AsNoTracking().Where(c => !c.Archived && !c.IsTemplate && !c.List.Archived).VisibleTo(viewer);

        var due = await _context.JbSteps.AsNoTracking()
            .Where(s => s.PersonId == me && s.DoneAt == null && s.DueDate != null && s.DueDate <= weekEnd && cards.Any(c => c.Id == s.CardId))
            .OrderBy(s => s.DueDate).ThenBy(s => s.Card.Code)
            .Select(s => new JbDueStepDto(s.Id, s.Text, s.DueDate!.Value, s.CardId, s.Card.Code, s.Card.Title,
                s.Card.Job != null
                    ? new JbClientDto(s.Card.Job.Client.Id, s.Card.Job.Client.Name, s.Card.Job.Client.Color, s.Card.Job.Client.LogoUrl)
                    : s.Card.Client != null ? new JbClientDto(s.Card.Client.Id, s.Card.Client.Name, s.Card.Client.Color, s.Card.Client.LogoUrl) : null))
            .ToListAsync(cancellationToken);

        var inMyList = cards.Where(c => c.List.PersonId == me || c.Mirrors.Any(m => m.List.PersonId == me));
        var mySteps = cards.Where(c => c.Steps.Any(s => s.PersonId == me && s.DoneAt == null)).Except(inMyList);
        var following = cards.Where(c => c.Followers.Any(f => f.PersonId == me)).Except(inMyList).Except(mySteps);

        return new JbMeDto(
            due,
            await JbTiles.Query(inMyList
                    .OrderBy(c => c.List.PersonId == me ? 0 : 1)
                    .ThenBy(c => c.List.SortOrder)
                    .ThenBy(c => c.List.PersonId == me ? c.SortOrder : c.Mirrors.Where(m => m.List.PersonId == me).Min(m => m.SortOrder)), today)
                .ToListAsync(cancellationToken),
            await JbTiles.Query(mySteps, today).ToListAsync(cancellationToken),
            await JbTiles.Query(following, today).ToListAsync(cancellationToken));
    }
}
