using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Models.Enums;
using Panwar.Api.Services.Timesheets;

namespace Panwar.Api.Services.JobBoard;

public interface IJbStepService
{
    Task<JbStepResultDto?> AddAsync(JbViewer viewer, Guid cardId, JbStepWriteRequest data, CancellationToken cancellationToken = default);
    Task<JbStepResultDto?> UpdateAsync(JbViewer viewer, Guid stepId, JbStepWriteRequest data, CancellationToken cancellationToken = default);
    Task<JbStepResultDto?> SetDoneAsync(JbViewer viewer, Guid stepId, bool done, CancellationToken cancellationToken = default);
    Task<JbStepResultDto?> DeleteAsync(JbViewer viewer, Guid stepId, CancellationToken cancellationToken = default);
    Task<JbStepResultDto?> ReorderAsync(JbViewer viewer, Guid cardId, IReadOnlyList<Guid> stepIds, CancellationToken cancellationToken = default);
    Task<JbStepResultDto?> ShiftLaterAsync(JbViewer viewer, Guid stepId, int days, CancellationToken cancellationToken = default);
}

public class JbStepService : IJbStepService
{
    private const int MaxText = 2000;
    private const int MaxShiftDays = 260;

    private readonly AppDbContext _context;
    private readonly IJbCardFinder _cards;
    private readonly IJbChanges _changes;

    public JbStepService(AppDbContext context, IJbCardFinder cards, IJbChanges changes)
    {
        _context = context;
        _cards = cards;
        _changes = changes;
    }

    public async Task<JbStepResultDto?> AddAsync(JbViewer viewer, Guid cardId, JbStepWriteRequest data, CancellationToken cancellationToken = default)
    {
        var card = await LoadCardAsync(viewer, cardId, cancellationToken);
        if (card is null) return null;

        var step = new JbStep
        {
            Id = Guid.NewGuid(),
            CardId = card.Id,
            Text = CleanText(data.Text),
            PersonId = data.PersonId,
            DueDate = data.DueDate,
            SortOrder = card.Steps.Count == 0 ? 0 : card.Steps.Max(s => s.SortOrder) + 1
        };
        if (step.PersonId is { } personId) await PersonNameAsync(personId, cancellationToken);
        card.Steps.Add(step);
        _changes.Add(viewer, card, JbActivityKind.Edited, $"added the step \"{step.Text}\"");
        if (step.PersonId is { } given) _changes.Notify(viewer, card, JbNotificationKind.Step, [given], $"gave you \"{step.Text}\"", stepId: step.Id);
        return await SaveAsync(card, null, null, cancellationToken);
    }

    public async Task<JbStepResultDto?> UpdateAsync(JbViewer viewer, Guid stepId, JbStepWriteRequest data, CancellationToken cancellationToken = default)
    {
        var (card, step) = await LoadStepAsync(viewer, stepId, cancellationToken);
        if (card is null || step is null) return null;

        var text = CleanText(data.Text);
        if (text != step.Text)
        {
            step.Text = text;
            _changes.Add(viewer, card, JbActivityKind.Edited, $"renamed a step to \"{text}\"");
        }

        if (data.PersonId != step.PersonId)
        {
            var name = data.PersonId is { } personId ? await PersonNameAsync(personId, cancellationToken) : null;
            step.PersonId = data.PersonId;
            if (data.PersonId is { } given) _changes.Notify(viewer, card, JbNotificationKind.Step, [given], $"gave you \"{text}\"", stepId: step.Id);
            _changes.Add(viewer, card, JbActivityKind.People, name is null ? $"took the person off \"{text}\"" : $"gave \"{text}\" to {name}");
        }

        JbShiftPromptDto? shift = null;
        if (data.DueDate != step.DueDate)
        {
            if (step.DueDate is { } before && data.DueDate is { } after) shift = ShiftPrompt(card, step, JbWorkdays.Between(before, after, await JbHolidays.DatesAsync(_context, cancellationToken)));
            step.DueDate = data.DueDate;
            _changes.Add(viewer, card, JbActivityKind.Edited,
                data.DueDate is { } due ? $"set \"{text}\" due {Day(due)}" : $"cleared the due date on \"{text}\"");
        }
        return await SaveAsync(card, shift, null, cancellationToken);
    }

    public async Task<JbStepResultDto?> SetDoneAsync(JbViewer viewer, Guid stepId, bool done, CancellationToken cancellationToken = default)
    {
        var (card, step) = await LoadStepAsync(viewer, stepId, cancellationToken);
        if (card is null || step is null) return null;
        if (done == step.DoneAt is not null) return await SaveAsync(card, null, null, cancellationToken);

        step.DoneAt = done ? DateTime.UtcNow : null;
        step.DoneById = done ? viewer.PersonId : null;
        _changes.Add(viewer, card, JbActivityKind.Ticked, done ? $"ticked \"{step.Text}\"" : $"unticked \"{step.Text}\"");
        if (!done) return await SaveAsync(card, null, null, cancellationToken);

        var today = TsCalendar.Today;
        var shift = step.DueDate is { } due && due < today
            ? ShiftPrompt(card, step, JbWorkdays.Between(due, today, await JbHolidays.DatesAsync(_context, cancellationToken)))
            : null;
        return await SaveAsync(card, shift, await MovePromptAsync(viewer, card, step, cancellationToken), cancellationToken);
    }

    public async Task<JbStepResultDto?> DeleteAsync(JbViewer viewer, Guid stepId, CancellationToken cancellationToken = default)
    {
        var (card, step) = await LoadStepAsync(viewer, stepId, cancellationToken);
        if (card is null || step is null) return null;

        card.Steps.Remove(step);
        _context.JbSteps.Remove(step);
        _changes.Add(viewer, card, JbActivityKind.Edited, $"removed the step \"{step.Text}\"");
        return await SaveAsync(card, null, null, cancellationToken);
    }

    public async Task<JbStepResultDto?> ReorderAsync(JbViewer viewer, Guid cardId, IReadOnlyList<Guid> stepIds, CancellationToken cancellationToken = default)
    {
        var card = await LoadCardAsync(viewer, cardId, cancellationToken);
        if (card is null) return null;
        if (stepIds.Distinct().Count() != card.Steps.Count || card.Steps.Any(s => !stepIds.Contains(s.Id)))
            throw new JbValidationException("The checklist changed, so reload and try again");

        var order = stepIds.Select((id, index) => (id, index)).ToDictionary(x => x.id, x => x.index);
        foreach (var step in card.Steps) step.SortOrder = order[step.Id];
        return await SaveAsync(card, null, null, cancellationToken);
    }

    public async Task<JbStepResultDto?> ShiftLaterAsync(JbViewer viewer, Guid stepId, int days, CancellationToken cancellationToken = default)
    {
        var (card, step) = await LoadStepAsync(viewer, stepId, cancellationToken);
        if (card is null || step is null) return null;
        if (days == 0 || Math.Abs(days) > MaxShiftDays) throw new JbValidationException("Move by 1 to 260 working days");

        var later = LaterSteps(card, step);
        var holidays = await JbHolidays.DatesAsync(_context, cancellationToken);
        foreach (var s in later) s.DueDate = JbWorkdays.Add(s.DueDate!.Value, days, holidays);
        if (later.Count > 0)
            _changes.Add(viewer, card, JbActivityKind.Edited,
                $"moved {later.Count} later {(later.Count == 1 ? "step" : "steps")} {(days > 0 ? "back" : "forward")} {Math.Abs(days)} working {(Math.Abs(days) == 1 ? "day" : "days")}");
        return await SaveAsync(card, null, null, cancellationToken);
    }

    private async Task<JbCard?> LoadCardAsync(JbViewer viewer, Guid cardId, CancellationToken cancellationToken)
    {
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card is not null) await _context.Entry(card).Collection(c => c.Steps).LoadAsync(cancellationToken);
        return card;
    }

    private async Task<(JbCard?, JbStep?)> LoadStepAsync(JbViewer viewer, Guid stepId, CancellationToken cancellationToken)
    {
        var cardId = await _context.JbSteps.Where(s => s.Id == stepId).Select(s => (Guid?)s.CardId).FirstOrDefaultAsync(cancellationToken);
        if (cardId is null) return (null, null);
        var card = await LoadCardAsync(viewer, cardId.Value, cancellationToken);
        return (card, card?.Steps.FirstOrDefault(s => s.Id == stepId));
    }

    private async Task<JbStepResultDto> SaveAsync(JbCard card, JbShiftPromptDto? shift, JbMovePromptDto? move, CancellationToken cancellationToken)
    {
        card.UpdatedAt = DateTime.UtcNow;
        await _changes.SaveAsync(cancellationToken);
        return new JbStepResultDto(card.Steps.OrderBy(s => s.SortOrder).Select(JbSteps.ToDto).ToList(), shift, move);
    }

    private async Task<string> PersonNameAsync(Guid personId, CancellationToken cancellationToken)
    {
        var person = await _context.TsPeople.AsNoTracking().FirstOrDefaultAsync(p => p.Id == personId && !p.Archived, cancellationToken)
            ?? throw new JbValidationException("That person is no longer on the team");
        return person.FirstName;
    }

    private async Task<JbMovePromptDto?> MovePromptAsync(JbViewer viewer, JbCard card, JbStep ticked, CancellationToken cancellationToken)
    {
        var next = card.Steps.Where(s => s.DoneAt is null && s.SortOrder > ticked.SortOrder).MinBy(s => s.SortOrder);
        if (next?.PersonId is not { } personId || personId == viewer.PersonId) return null;
        return await _context.JbLists.AsNoTracking()
            .Where(l => l.PersonId == personId && !l.Archived && l.Id != card.ListId)
            .OrderBy(l => l.SortOrder)
            .Select(l => new JbMovePromptDto(l.Id, l.Name))
            .FirstOrDefaultAsync(cancellationToken);
    }

    private static List<JbStep> LaterSteps(JbCard card, JbStep step)
        => card.Steps.Where(s => s.SortOrder > step.SortOrder && s.DoneAt is null && s.DueDate is not null).ToList();

    private static JbShiftPromptDto? ShiftPrompt(JbCard card, JbStep step, int days)
    {
        var later = LaterSteps(card, step).Count;
        return days == 0 || later == 0 ? null : new JbShiftPromptDto(step.Id, step.Text, days, later);
    }

    private static string CleanText(string value)
    {
        var text = value.Trim();
        if (text.Length == 0) throw new JbValidationException("Give the step some text");
        if (text.Length > MaxText) throw new JbValidationException($"Steps can be up to {MaxText} characters");
        return text;
    }

    private static string Day(DateOnly date) => date.ToString("d MMM", CultureInfo.InvariantCulture);
}

public static class JbSteps
{
    public static JbStepDto ToDto(JbStep s) => new(s.Id, s.Text, s.PersonId, s.DueDate, s.DoneAt, s.SortOrder);
}
