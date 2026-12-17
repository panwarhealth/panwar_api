using Panwar.Api.Models;
using Panwar.Api.Services.JobBoard;

namespace Panwar.Api.Tests;

public class JbTemplateDatesTests
{
    private static JbStep Step(DateOnly? due) => new() { Text = "Step", DueDate = due };
    private static readonly HashSet<DateOnly> None = [];

    [Fact]
    public void Gaps_are_working_days_between_steps()
    {
        var steps = new[] { Step(new(2026, 12, 4)), Step(new(2026, 12, 7)), Step(new(2026, 12, 10)) };
        Assert.Equal([0, 1, 3], JbTemplateDates.Gaps(steps, None));
    }

    [Fact]
    public void A_step_without_a_date_gets_no_gap_and_the_next_gap_counts_from_the_last_dated_step()
    {
        var steps = new[] { Step(new(2026, 12, 7)), Step(null), Step(new(2026, 12, 9)) };
        Assert.Equal([0, 0, 2], JbTemplateDates.Gaps(steps, None));
    }

    [Fact]
    public void Fill_starts_on_the_start_date_and_skips_weekends()
    {
        var dates = JbTemplateDates.Fill(new DateOnly(2026, 12, 4), [0, 1, 3], None);
        Assert.Equal([new DateOnly(2026, 12, 4), new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 10)], dates);
    }

    [Fact]
    public void Fill_moves_a_weekend_start_to_monday()
    {
        Assert.Equal(new DateOnly(2026, 12, 7), JbTemplateDates.Fill(new DateOnly(2026, 12, 5), [0], None).Single());
    }

    [Fact]
    public void Saving_then_filling_from_the_same_start_gives_the_same_dates()
    {
        var original = new DateOnly?[] { new(2026, 12, 1), new(2026, 12, 3), new(2026, 12, 8), new(2026, 12, 21) };
        var gaps = JbTemplateDates.Gaps(original.Select(Step).ToList(), None);
        Assert.Equal(original.Select(d => d!.Value), JbTemplateDates.Fill(original[0]!.Value, gaps, None));
    }

    [Fact]
    public void Fill_skips_public_holidays()
    {
        HashSet<DateOnly> christmas = [new(2026, 12, 25), new(2026, 12, 28)];
        var dates = JbTemplateDates.Fill(new DateOnly(2026, 12, 25), [0, 1], christmas);
        Assert.Equal([new DateOnly(2026, 12, 29), new DateOnly(2026, 12, 30)], dates);
    }
}
