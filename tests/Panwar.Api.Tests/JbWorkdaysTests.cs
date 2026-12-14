using Panwar.Api.Services.JobBoard;

namespace Panwar.Api.Tests;

public class JbWorkdaysTests
{
    private static readonly DateOnly Friday = new(2026, 12, 4);
    private static readonly DateOnly Monday = new(2026, 12, 7);

    [Fact]
    public void Add_skips_the_weekend()
    {
        Assert.Equal(Monday, JbWorkdays.Add(Friday, 1));
        Assert.Equal(new DateOnly(2026, 12, 8), JbWorkdays.Add(Friday, 2));
    }

    [Fact]
    public void Add_goes_backwards_over_the_weekend()
    {
        Assert.Equal(Friday, JbWorkdays.Add(Monday, -1));
    }

    [Fact]
    public void Add_from_a_saturday_lands_on_monday()
    {
        Assert.Equal(Monday, JbWorkdays.Add(new DateOnly(2026, 12, 5), 1));
    }

    [Fact]
    public void Add_zero_leaves_the_date_alone()
    {
        Assert.Equal(Friday, JbWorkdays.Add(Friday, 0));
    }

    [Fact]
    public void Between_counts_working_days_only()
    {
        Assert.Equal(1, JbWorkdays.Between(Friday, Monday));
        Assert.Equal(5, JbWorkdays.Between(Friday, new DateOnly(2026, 12, 11)));
        Assert.Equal(0, JbWorkdays.Between(Friday, new DateOnly(2026, 12, 6)));
    }

    [Fact]
    public void Between_is_negative_when_the_date_moves_earlier()
    {
        Assert.Equal(-1, JbWorkdays.Between(Monday, Friday));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(7)]
    [InlineData(23)]
    public void Add_then_between_round_trips(int days)
    {
        Assert.Equal(days, JbWorkdays.Between(Monday, JbWorkdays.Add(Monday, days)));
    }
}
