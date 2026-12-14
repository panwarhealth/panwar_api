using Panwar.Api.Models;
using Panwar.Api.Models.Enums;
using Panwar.Api.Services.JobBoard;

namespace Panwar.Api.Tests;

public class JbFollowRulesTests
{
    private static readonly Guid Sam = Guid.NewGuid();
    private static readonly Guid Jordan = Guid.NewGuid();
    private static readonly Guid Morgan = Guid.NewGuid();

    private static JbStep Step(Guid? personId, bool done = false)
        => new() { Text = "Copy check", PersonId = personId, DoneAt = done ? DateTime.UtcNow : null };

    [Fact]
    public void The_list_owner_follows()
    {
        var followers = JbFollowRules.Followers([Sam], [], []);
        Assert.Equal(JbFollowReason.InTheirList, Assert.Single(followers).Reason);
    }

    [Fact]
    public void Someone_with_an_open_step_follows()
    {
        var followers = JbFollowRules.Followers([null], [Step(Jordan)], []);
        Assert.Equal(JbFollowReason.OnTheChecklist, Assert.Single(followers).Reason);
    }

    [Fact]
    public void Someone_whose_steps_are_all_ticked_stops_following()
    {
        Assert.Empty(JbFollowRules.Followers([null], [Step(Jordan, done: true)], []));
    }

    [Fact]
    public void A_person_is_listed_once_with_the_first_reason()
    {
        var followers = JbFollowRules.Followers([Sam], [Step(Sam), Step(Jordan)], [Sam, Morgan]);
        Assert.Equal(3, followers.Count);
        Assert.Equal(JbFollowReason.InTheirList, followers.Single(f => f.PersonId == Sam).Reason);
        Assert.Equal(JbFollowReason.AddedByAdmin, followers.Single(f => f.PersonId == Morgan).Reason);
    }
}
