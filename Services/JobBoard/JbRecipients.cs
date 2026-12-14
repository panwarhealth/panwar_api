using Panwar.Api.Models.Enums;

namespace Panwar.Api.Services.JobBoard;

public sealed record JbCardAudience(bool IsPrivate, IReadOnlyCollection<Guid> Access, IReadOnlyCollection<Guid> Followers);

public static class JbRecipients
{
    public static IReadOnlyList<(Guid PersonId, JbNotice Notice)> Pick(
        IReadOnlyList<JbNotice> notices, JbCardAudience card, IReadOnlyDictionary<Guid, bool> boardAccess)
    {
        bool CanSee(Guid personId, Guid actorId)
            => personId != actorId && boardAccess.TryGetValue(personId, out var isAdmin) && (!card.IsPrivate || isAdmin || card.Access.Contains(personId));

        var rows = new List<(Guid, JbNotice)>();
        var told = new HashSet<Guid>();
        foreach (var notice in notices.Where(n => n.Kind != JbNotificationKind.Follow))
            foreach (var personId in notice.To.Where(id => CanSee(id, notice.ActorId)))
            {
                told.Add(personId);
                rows.Add((personId, notice));
            }
        foreach (var notice in notices.Where(n => n.Kind == JbNotificationKind.Follow))
            foreach (var personId in card.Followers.Where(id => !told.Contains(id) && CanSee(id, notice.ActorId)))
                rows.Add((personId, notice));
        return rows;
    }
}
