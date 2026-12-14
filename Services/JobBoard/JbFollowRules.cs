using Panwar.Api.Models;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Models.Enums;

namespace Panwar.Api.Services.JobBoard;

public static class JbFollowRules
{
    public static IReadOnlyList<JbFollowerDto> Followers(
        IEnumerable<Guid?> listPersonIds, IEnumerable<JbStep> steps, IEnumerable<Guid> addedByAdmin)
    {
        var followers = new List<JbFollowerDto>();
        void Add(Guid? personId, JbFollowReason reason)
        {
            if (personId is { } id && followers.All(f => f.PersonId != id)) followers.Add(new JbFollowerDto(id, reason));
        }

        foreach (var id in listPersonIds) Add(id, JbFollowReason.InTheirList);
        foreach (var step in steps.Where(s => s.DoneAt is null)) Add(step.PersonId, JbFollowReason.OnTheChecklist);
        foreach (var id in addedByAdmin) Add(id, JbFollowReason.AddedByAdmin);
        return followers;
    }
}
