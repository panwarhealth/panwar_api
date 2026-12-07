using Panwar.Api.Models.Enums;

namespace Panwar.Api.Services.Timesheets;

public static class TsReportScheduleTimes
{
    private const int SendHour = 7;
    private static readonly TimeSpan TickInterval = TimeSpan.FromMinutes(5);
    private static readonly TimeZoneInfo Sydney = TimeZoneInfo.FindSystemTimeZoneById("Australia/Sydney");

    public static DateTime NextSend(TsReportFrequency frequency, DateTime utcNow)
    {
        if (frequency == TsReportFrequency.FiveMinutes)
            return new DateTime(utcNow.Ticks - utcNow.Ticks % TickInterval.Ticks, DateTimeKind.Utc) + TickInterval;

        var local = TimeZoneInfo.ConvertTimeFromUtc(utcNow, Sydney);
        var today = DateOnly.FromDateTime(local);
        var day = frequency == TsReportFrequency.Weekly ? TsCalendar.WeekStart(today) : new DateOnly(today.Year, today.Month, 1);
        while (day.ToDateTime(new TimeOnly(SendHour, 0)) <= local)
            day = frequency == TsReportFrequency.Weekly ? day.AddDays(7) : day.AddMonths(1);
        return TimeZoneInfo.ConvertTimeToUtc(day.ToDateTime(new TimeOnly(SendHour, 0)), Sydney);
    }

    public static (DateOnly From, DateOnly To) PeriodBefore(TsReportFrequency frequency, DateTime utcNow)
    {
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(utcNow, Sydney));
        if (frequency != TsReportFrequency.Monthly)
        {
            var thisWeek = TsCalendar.WeekStart(today);
            return (thisWeek.AddDays(-7), thisWeek.AddDays(-1));
        }
        var thisMonth = new DateOnly(today.Year, today.Month, 1);
        return (thisMonth.AddMonths(-1), thisMonth.AddDays(-1));
    }
}
