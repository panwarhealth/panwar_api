using Panwar.Api.Services.JobBoard.Trello;

namespace Panwar.Api.Tests;

public class JbTrelloRulesTests
{
    [Theory]
    [InlineData("TST0101 | Spring HCP eDM series", "TST0101", "Spring HCP eDM series")]
    [InlineData("abc12 - Leaflet", "ABC12", "Leaflet")]
    [InlineData("CLIENT DETAILS | COMPANIES", null, "CLIENT DETAILS | COMPANIES")]
    [InlineData("PH WRITER BRIEF", null, "PH WRITER BRIEF")]
    public void Splits_a_job_code_from_the_card_name(string name, string? code, string title)
    {
        Assert.Equal((code, title), JbTrelloRules.SplitName(name));
    }

    [Theory]
    [InlineData("WITH SAM", "SAM")]
    [InlineData("SAM THIS WEEK", "SAM")]
    [InlineData("WITH CLIENT", "CLIENT")]
    [InlineData("SAM | WATCH LIST", null)]
    [InlineData("WITH ALEX (FREELANCE DESIGN)", null)]
    public void Finds_the_person_a_list_belongs_to(string list, string? owner)
    {
        Assert.Equal(owner, JbTrelloRules.ListOwner(list));
    }

    [Theory]
    [InlineData("SAM NEXT WEEK", "SAM")]
    [InlineData("SAM | WATCH LIST | NEXT WEEK", null)]
    public void Only_plain_next_week_lists_fold_into_a_main_list(string list, string? owner)
    {
        Assert.Equal(owner, JbTrelloRules.NextWeekOwner(list));
    }

    [Fact]
    public void Turns_trello_usernames_into_first_name_mentions()
    {
        var sam = Guid.NewGuid();
        var map = new Dictionary<string, (Guid, string)> { ["samkerr7"] = (sam, "Sam") };
        var (text, ids) = JbTrelloRules.Mentions("@samkerr7 please check, FYI @unknown1 and a@b.com", map);
        Assert.Equal("@Sam please check, FYI @unknown1 and a@b.com", text);
        Assert.Equal([sam], ids);
    }

    [Fact]
    public void Uses_the_sydney_date_for_a_utc_due_time()
    {
        Assert.Equal(new DateOnly(2021, 10, 8), JbTrelloRules.SydneyDate(new DateTime(2021, 10, 7, 13, 0, 0, DateTimeKind.Utc)));
    }

    [Fact]
    public void Reads_the_creation_time_from_a_trello_id()
    {
        Assert.Equal(new DateTime(2021, 10, 7, 7, 39, 7, DateTimeKind.Utc), JbTrelloRules.CreatedAt("615ea41b5f6a6d7274c0d33d"));
    }

    [Fact]
    public void Moves_comment_links_into_attachments()
    {
        var (text, links) = JbTrelloRules.CommentLinks(
            "**08.12** Amends in [TST0101 Leaflet\\_V2.pdf](https://example.sharepoint.com/a?e=1 \"\u200c\") and https://example.com/b");
        Assert.Equal("08.12 Amends in TST0101 Leaflet_V2.pdf and https://example.com/b", text);
        Assert.Equal([("TST0101 Leaflet_V2.pdf", "https://example.sharepoint.com/a?e=1"), ("https://example.com/b", "https://example.com/b")], links);
    }

    [Fact]
    public void Cleans_markdown_and_usernames_out_of_step_text()
    {
        var sam = Guid.NewGuid();
        var map = new Dictionary<string, (Guid, string)> { ["samkerr7"] = (sam, "Sam") };
        Assert.Equal("TST-1 sent, @Sam to check", JbTrelloRules.StepText(" **TST-1** sent, @samkerr7 to check ", map));
    }
}
