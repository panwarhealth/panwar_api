using System.Text;

namespace Panwar.Api.Services;

public sealed class IcsWriter
{
    private const int MaxLine = 74;
    private readonly StringBuilder _ics = new();

    public IcsWriter(string productId, string calendarName)
    {
        Line("BEGIN:VCALENDAR");
        Line("VERSION:2.0");
        Line($"PRODID:{productId}");
        Line("CALSCALE:GREGORIAN");
        Line($"X-WR-CALNAME:{Escape(calendarName)}");
    }

    public void AllDayEvent(string uid, DateTime stamp, DateOnly start, DateOnly end, string summary, string description)
    {
        Line("BEGIN:VEVENT");
        Line($"UID:{uid}");
        Line($"DTSTAMP:{stamp.ToUniversalTime():yyyyMMdd'T'HHmmss'Z'}");
        Line($"DTSTART;VALUE=DATE:{start:yyyyMMdd}");
        Line($"DTEND;VALUE=DATE:{end.AddDays(1):yyyyMMdd}");
        Line($"SUMMARY:{Escape(summary)}");
        Line($"DESCRIPTION:{Escape(description)}");
        Line("TRANSP:TRANSPARENT");
        Line("END:VEVENT");
    }

    public override string ToString() => new StringBuilder(_ics.ToString()).Append("END:VCALENDAR\r\n").ToString();

    private void Line(string text)
    {
        var rest = text;
        _ics.Append(rest[..Math.Min(MaxLine, rest.Length)]).Append("\r\n");
        for (rest = rest[Math.Min(MaxLine, rest.Length)..]; rest.Length > 0; rest = rest[Math.Min(MaxLine - 1, rest.Length)..])
            _ics.Append(' ').Append(rest[..Math.Min(MaxLine - 1, rest.Length)]).Append("\r\n");
    }

    private static string Escape(string text)
        => text.Replace("\\", "\\\\").Replace(";", "\\;").Replace(",", "\\,").Replace("\r", "").Replace("\n", "\\n");
}
