namespace Panwar.Api.Services.JobBoard;

public static class JbWorkdays
{
    public static bool IsWorkday(DateOnly date, IReadOnlySet<DateOnly> holidays)
        => date.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday) && !holidays.Contains(date);

    public static DateOnly Add(DateOnly date, int days, IReadOnlySet<DateOnly> holidays)
    {
        var step = Math.Sign(days);
        for (var left = Math.Abs(days); left > 0;)
        {
            date = date.AddDays(step);
            if (IsWorkday(date, holidays)) left--;
        }
        return date;
    }

    public static int Between(DateOnly from, DateOnly to, IReadOnlySet<DateOnly> holidays)
    {
        if (to < from) return -Between(to, from, holidays);
        var count = 0;
        for (var d = from.AddDays(1); d <= to; d = d.AddDays(1))
            if (IsWorkday(d, holidays)) count++;
        return count;
    }
}
