using Panwar.Api.Services;

namespace Panwar.Api.Tests;

public class IcsWriterTests
{
    [Fact]
    public void Writes_an_all_day_event_with_an_exclusive_end_date()
    {
        var ics = new IcsWriter("-//Test//EN", "Test");
        ics.AllDayEvent("1@test", new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc), new DateOnly(2026, 12, 11), new DateOnly(2026, 12, 11), "Copy check", "NWP0147");
        var text = ics.ToString();
        Assert.Contains("DTSTART;VALUE=DATE:20261211\r\n", text);
        Assert.Contains("DTEND;VALUE=DATE:20261212\r\n", text);
        Assert.StartsWith("BEGIN:VCALENDAR\r\n", text);
        Assert.EndsWith("END:VCALENDAR\r\n", text);
    }

    [Fact]
    public void Folds_long_lines_and_escapes_commas()
    {
        var ics = new IcsWriter("-//Test//EN", "Test");
        ics.AllDayEvent("1@test", DateTime.UtcNow, new DateOnly(2026, 12, 11), new DateOnly(2026, 12, 11), new string('a', 100) + ", b", "x");
        var lines = ics.ToString().Split("\r\n");
        Assert.All(lines, l => Assert.True(l.Length <= 74));
        Assert.Contains(lines, l => l.StartsWith(' ') && l.Contains("\\, b"));
    }
}
