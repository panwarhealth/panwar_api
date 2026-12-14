using Panwar.Api.Services.JobBoard;

namespace Panwar.Api.Tests;

public class JbQuotedHoursTests
{
    [Fact]
    public void Fills_the_placeholder_on_the_quoted_hours_line_only()
    {
        var filled = JbQuotedHours.Fill("Brief: XXX\nQuoted hours: XXX\nNotes", 12.5m);
        Assert.Equal("Brief: XXX\nQuoted hours: 12.5\nNotes", filled);
    }

    [Fact]
    public void Leaves_a_description_without_the_line_alone()
    {
        Assert.Equal("Nothing here", JbQuotedHours.Fill("Nothing here", 8));
    }
}
