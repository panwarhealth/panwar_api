using Panwar.Api.Models.Enums;
using Panwar.Api.Services.JobBoard;

namespace Panwar.Api.Tests;

public class JbRecipientsTests
{
    private static readonly Guid Actor = Guid.NewGuid();
    private static readonly Guid Sam = Guid.NewGuid();
    private static readonly Guid Alex = Guid.NewGuid();
    private static readonly Guid Admin = Guid.NewGuid();
    private static readonly Guid Leaver = Guid.NewGuid();
    private static readonly Guid Card = Guid.NewGuid();

    private static readonly Dictionary<Guid, bool> Board = new() { [Actor] = false, [Sam] = false, [Alex] = false, [Admin] = true };

    private static JbNotice Tag(params Guid[] to) => new(Actor, Card, JbNotificationKind.Tag, to, "tagged you", null, null);
    private static JbNotice Follow() => new(Actor, Card, JbNotificationKind.Follow, [], "commented", null, null);
    private static JbCardAudience Open(params Guid[] followers) => new(false, [], followers);

    [Fact]
    public void Never_tells_the_person_who_did_it()
    {
        var rows = JbRecipients.Pick([Tag(Actor, Sam), Follow()], Open(Actor, Alex), Board);
        Assert.DoesNotContain(rows, r => r.PersonId == Actor);
    }

    [Fact]
    public void A_tagged_follower_gets_the_tag_not_a_second_follow_notice()
    {
        var rows = JbRecipients.Pick([Tag(Sam), Follow()], Open(Sam, Alex), Board);
        Assert.Single(rows, r => r.PersonId == Sam);
        Assert.Equal(JbNotificationKind.Tag, rows.Single(r => r.PersonId == Sam).Notice.Kind);
        Assert.Equal(JbNotificationKind.Follow, rows.Single(r => r.PersonId == Alex).Notice.Kind);
    }

    [Fact]
    public void Nobody_without_board_access_is_told()
    {
        var rows = JbRecipients.Pick([Tag(Leaver), Follow()], Open(Leaver), Board);
        Assert.Empty(rows);
    }

    [Fact]
    public void A_private_card_only_tells_people_on_it_and_admins()
    {
        var card = new JbCardAudience(true, [Sam], [Sam, Alex, Admin]);
        var rows = JbRecipients.Pick([Tag(Alex), Follow()], card, Board);
        Assert.Equal(new[] { Sam, Admin }.Order(), rows.Select(r => r.PersonId).Order());
        Assert.DoesNotContain(rows, r => r.PersonId == Alex);
    }
}
