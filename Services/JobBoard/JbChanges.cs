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
    private sealed record Notice(Guid ActorId, Guid CardId, JbNotificationKind Kind, IReadOnlyList<Guid> To, string Text, Guid? CommentId, Guid? StepId);

    private readonly AppDbContext _context;
    private readonly IJbPeopleService _people;
    private readonly List<Notice> _pending = [];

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
        if (TellsFollowers(kind, text)) _pending.Add(new Notice(viewer.PersonId, card.Id, JbNotificationKind.Follow, [], text, commentId, null));
    }

    public void Notify(JbViewer viewer, JbCard card, JbNotificationKind kind, IEnumerable<Guid> to, string text, Guid? commentId = null, Guid? stepId = null)
        => _pending.Add(new Notice(viewer.PersonId, card.Id, kind, to.Distinct().ToList(), text, commentId, stepId));

    public async Task SaveAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
        if (_pending.Count == 0) return;

        var pending = _pending.ToList();
        _pending.Clear();
        var audience = await _people.AudienceAsync(cancellationToken);
        var cardIds = pending.Select(n => n.CardId).Distinct().ToList();
        var cards = await _context.JbCards.AsNoTracking()
            .Where(c => cardIds.Contains(c.Id))
            .Select(c => new
            {
                c.Id,
                c.IsPrivate,
                Access = c.Access.Select(a => a.PersonId).ToList(),
                Followers = c.Mirrors.Select(m => m.List.PersonId)
                    .Append(c.List.PersonId)
                    .Concat(c.Steps.Where(s => s.DoneAt == null).Select(s => s.PersonId))
                    .Concat(c.Followers.Select(f => (Guid?)f.PersonId))
                    .Where(id => id != null).Select(id => id!.Value).Distinct().ToList()
            })
            .ToDictionaryAsync(c => c.Id, cancellationToken);

        var rows = new List<(Guid PersonId, Notice Notice)>();
        foreach (var group in pending.GroupBy(n => n.CardId))
        {
            if (!cards.TryGetValue(group.Key, out var card)) continue;
            bool CanSee(Guid personId, Guid actorId)
                => personId != actorId && audience.TryGetValue(personId, out var isAdmin) && (!card.IsPrivate || isAdmin || card.Access.Contains(personId));

            var direct = group.Where(n => n.Kind != JbNotificationKind.Follow).ToList();
            var told = new HashSet<Guid>();
            foreach (var notice in direct)
                foreach (var personId in notice.To.Where(id => CanSee(id, notice.ActorId)))
                {
                    told.Add(personId);
                    rows.Add((personId, notice));
                }
            foreach (var notice in group.Where(n => n.Kind == JbNotificationKind.Follow))
                foreach (var personId in card.Followers.Where(id => !told.Contains(id) && CanSee(id, notice.ActorId)))
                    rows.Add((personId, notice));
        }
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

public static class JbActivityText
{
    public const string EditedDetails = "edited the job details";
}

public static class JbCardLabel
{
    public static string Of(JbCard card) => string.IsNullOrEmpty(card.Code) ? card.Title : $"{card.Code} | {card.Title}";
}
