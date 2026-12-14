using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models;
using Panwar.Api.Models.Enums;
using Panwar.Api.Services.Timesheets;

namespace Panwar.Api.Services.JobBoard;

public interface IJbReminderService
{
    Task<int> CreateDueAsync(CancellationToken cancellationToken = default);
}

public class JbReminderService : IJbReminderService
{
    private const int MorningHour = 7;
    private static readonly TimeZoneInfo Sydney = TimeZoneInfo.FindSystemTimeZoneById("Australia/Sydney");

    private readonly AppDbContext _context;
    private readonly IJbPeopleService _people;

    public JbReminderService(AppDbContext context, IJbPeopleService people)
    {
        _context = context;
        _people = people;
    }

    public async Task<int> CreateDueAsync(CancellationToken cancellationToken = default)
    {
        if (TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Sydney).Hour < MorningHour) return 0;
        var today = TsCalendar.Today;
        var tomorrow = today.AddDays(1);

        var steps = await _context.JbSteps.AsNoTracking()
            .Where(s => s.DoneAt == null && (s.DueDate == today || s.DueDate == tomorrow) && !s.Card.Archived && !s.Card.IsTemplate)
            .Select(s => new
            {
                s.Id, s.CardId, s.Text, s.DueDate, s.Card.IsPrivate,
                PersonId = s.PersonId ?? s.Card.List.PersonId,
                Access = s.Card.Access.Select(a => a.PersonId).ToList()
            })
            .Where(s => s.PersonId != null)
            .ToListAsync(cancellationToken);
        if (steps.Count == 0) return 0;

        var stepIds = steps.Select(s => s.Id).ToList();
        var done = await _context.JbNotifications.AsNoTracking()
            .Where(n => n.ReminderOn == today && n.StepId != null && stepIds.Contains(n.StepId.Value))
            .Select(n => new { n.StepId, n.PersonId })
            .ToListAsync(cancellationToken);
        var audience = await _people.AudienceAsync(cancellationToken);
        var people = steps.Select(s => s.PersonId!.Value).Distinct().ToList();
        var settings = await _context.JbNotifySettings.AsNoTracking()
            .Where(s => people.Contains(s.PersonId) && s.Kind == JbNotificationKind.Due)
            .ToDictionaryAsync(s => s.PersonId, cancellationToken);

        var created = 0;
        foreach (var step in steps)
        {
            var personId = step.PersonId!.Value;
            if (done.Any(d => d.StepId == step.Id && d.PersonId == personId)) continue;
            if (!audience.TryGetValue(personId, out var isAdmin) || (step.IsPrivate && !isAdmin && !step.Access.Contains(personId))) continue;
            var setting = settings.GetValueOrDefault(personId);
            var bell = setting?.Bell ?? JbNotifyDefaults.Bell(JbNotificationKind.Due);
            var email = setting?.Email ?? JbNotifyDefaults.Email(JbNotificationKind.Due);
            if (!bell && !email) continue;

            _context.JbNotifications.Add(new JbNotification
            {
                Id = Guid.NewGuid(),
                PersonId = personId,
                Kind = JbNotificationKind.Due,
                CardId = step.CardId,
                StepId = step.Id,
                Text = step.DueDate == today ? $"\"{step.Text}\" is due today" : $"\"{step.Text}\" is due tomorrow",
                ReminderOn = today,
                InBell = bell,
                Email = email,
                CreatedAt = DateTime.UtcNow
            });
            created++;
        }
        await _context.SaveChangesAsync(cancellationToken);
        return created;
    }
}
