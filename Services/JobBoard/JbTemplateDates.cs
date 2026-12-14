using Panwar.Api.Models;

namespace Panwar.Api.Services.JobBoard;

public static class JbTemplateDates
{
    public static IReadOnlyList<int> Gaps(IReadOnlyList<JbStep> steps)
    {
        var gaps = new List<int>();
        DateOnly? previous = null;
        foreach (var step in steps)
        {
            gaps.Add(previous is { } p && step.DueDate is { } d ? Math.Max(0, JbWorkdays.Between(p, d)) : 0);
            previous = step.DueDate ?? previous;
        }
        return gaps;
    }

    public static IReadOnlyList<DateOnly> Fill(DateOnly start, IReadOnlyList<int> gaps)
    {
        var first = JbWorkdays.IsWorkday(start) ? start : JbWorkdays.Add(start, 1);
        var dates = new List<DateOnly>();
        foreach (var gap in gaps) dates.Add(dates.Count == 0 ? first : JbWorkdays.Add(dates[^1], gap));
        return dates;
    }
}
