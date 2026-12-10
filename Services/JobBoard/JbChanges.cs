using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models;
using Panwar.Api.Models.Enums;

namespace Panwar.Api.Services.JobBoard;

public interface IJbChanges
{
    void Add(JbViewer viewer, JbCard card, JbActivityKind kind, string text, Guid? commentId = null);
    void Notify(JbViewer viewer, JbCard card, JbNotificationKind kind, IEnumerable<Guid> to, string text, Guid? commentId = null, Guid? stepId = null);
    Task SaveAsync(CancellationToken cancellationToken = default);
}

public class JbChanges : IJbChanges
{
    private readonly AppDbContext _context;
    private readonly IJbPeopleService _people;
    private readonly List<JbNotice> _pending = [];

    public JbChanges(AppDbContext context, IJbPeopleService people)
    {
        _context = context;
        _people = people;
    }

    public void Add(JbViewer viewer, JbCard card, JbActivityKind kind, string text, Guid? commentId = null)
    {
        _context.JbActivities.Add(new JbActivity
        {
            Id = Guid.NewGuid(),
            At = DateTime.UtcNow,
            PersonId = viewer.PersonId,
            Kind = kind,
            CardId = card.Id,
            CardLabel = JbCardLabel.Of(card),
            Text = text
        });
        if (TellsFollowers(kind, text)) _pending.Add(new JbNotice(viewer.PersonId, card.Id, JbNotificationKind.Follow, [], text, commentId, null));
    }

    public void Notify(JbViewer viewer, JbCard card, JbNotificationKind kind, IEnumerable<Guid> to, string text, Guid? commentId = null, Guid? stepId = null)
        => _pending.Add(new JbNotice(viewer.PersonId, card.Id, kind, to.Distinct().ToList(), text, commentId, stepId));

    public async Task SaveAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
        if (_pending.Count == 0) return;

        var pending = _pending.ToList();
        _pending.Clear();
        var audience = await _people.AudienceAsync(cancellationToken);
        var cardIds = pending.Select(n => n.CardId).Distinct().ToList();
        var cards = (await _context.JbCards.AsNoTracking()
            .Where(c => cardIds.Contains(c.Id))
            .Select(c => new
            {
                c.Id,
                c.IsPrivate,
                Access = c.Access.Select(a => a.PersonId).ToList(),
                ListPeople = c.Mirrors.Select(m => m.List.PersonId).ToList(),
                ListPerson = c.List.PersonId,
                Steps = c.Steps.Select(st => new JbStep { Text = st.Text, PersonId = st.PersonId, DoneAt = st.DoneAt }).ToList(),
                Added = c.Followers.Select(f => f.PersonId).ToList()
            })
            .ToListAsync(cancellationToken))
            .ToDictionary(c => c.Id, c => new JbCardAudience(
                c.IsPrivate,
                c.Access,
                JbFollowRules.Followers(c.ListPeople.Prepend(c.ListPerson), c.Steps, c.Added).Select(f => f.PersonId).ToList()));

        var rows = pending.GroupBy(n => n.CardId)
            .Where(g => cards.ContainsKey(g.Key))
            .SelectMany(g =>
            {
                return JbRecipients.Pick(g.ToList(), cards[g.Key], audience);
            })
            .ToList();
        if (rows.Count == 0) return;

        var people = rows.Select(r => r.PersonId).Distinct().ToList();
        var settings = await _context.JbNotifySettings.AsNoTracking()
            .Where(s => people.Contains(s.PersonId))
            .ToDictionaryAsync(s => (s.PersonId, s.Kind), cancellationToken);

        foreach (var (personId, notice) in rows)
        {
            var setting = settings.GetValueOrDefault((personId, notice.Kind));
            var bell = setting?.Bell ?? JbNotifyDefaults.Bell(notice.Kind);
            var email = setting?.Email ?? JbNotifyDefaults.Email(notice.Kind);
            if (!bell && !email) continue;
            _context.JbNotifications.Add(new JbNotification
            {
                Id = Guid.NewGuid(),
                PersonId = personId,
                Kind = notice.Kind,
                CardId = notice.CardId,
                CommentId = notice.CommentId,
                StepId = notice.StepId,
                ActorId = notice.ActorId,
                Text = notice.Text,
                InBell = bell,
                Email = email,
                CreatedAt = DateTime.UtcNow
            });
        }
        await _context.SaveChangesAsync(cancellationToken);
    }

    private static bool TellsFollowers(JbActivityKind kind, string text)
        => kind != JbActivityKind.Ticked && text != JbActivityText.EditedDetails;
}

public sealed record JbNotice(Guid ActorId, Guid CardId, JbNotificationKind Kind, IReadOnlyList<Guid> To, string Text, Guid? CommentId, Guid? StepId);

public static class JbActivityText
{
    public const string EditedDetails = "edited the job details";
}

public static class JbCardLabel
{
    public static string Of(JbCard card) => string.IsNullOrEmpty(card.Code) ? card.Title : $"{card.Code} | {card.Title}";
}
