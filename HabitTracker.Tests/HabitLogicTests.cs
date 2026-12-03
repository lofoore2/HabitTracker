using HabitTracker.Core;

namespace HabitTracker.Tests;

public class HabitLogicTests
{
    private static readonly DateTime Today = TestData.Today;

    // ---- Склонение ----
    [Theory]
    [InlineData(0, "0 дней")]
    [InlineData(1, "1 день")]
    [InlineData(2, "2 дня")]
    [InlineData(4, "4 дня")]
    [InlineData(5, "5 дней")]
    [InlineData(11, "11 дней")]
    [InlineData(12, "12 дней")]
    [InlineData(14, "14 дней")]
    [InlineData(21, "21 день")]
    [InlineData(22, "22 дня")]
    [InlineData(25, "25 дней")]
    [InlineData(101, "101 день")]
    [InlineData(111, "111 дней")]
    [InlineData(365, "365 дней")]
    public void DaysText_Declension(int n, string expected)
        => Assert.Equal(expected, HabitTexts.DaysText(n));

    // ---- Справочники ----
    [Fact]
    public void Catalogs_UnknownKey_ReturnsDefault()
    {
        Assert.Equal(HabitIcons.GetGlyph(HabitIcons.Default),
            HabitIcons.GetGlyph("__нет_такого_ключа__"));
        Assert.Equal(HabitColors.GetHex(HabitColors.Default),
            HabitColors.GetHex("__нет_такого_ключа__"));
    }

    [Fact]
    public void Catalogs_EveryKeyResolvesToItsOwnValue()
    {
        foreach (var item in HabitIcons.All)
            Assert.Equal(item.Glyph, HabitIcons.GetGlyph(item.Key));

        foreach (var item in HabitColors.All)
            Assert.Equal(item.Hex, HabitColors.GetHex(item.Key));

        Assert.Equal(HabitIcons.All.Count, HabitIcons.Options.Count);
        Assert.Equal(HabitColors.All.Count, HabitColors.Options.Count);
    }

    // ---- Цель ----
    [Theory]
    [InlineData(1, true)]
    [InlineData(365, true)]
    [InlineData(0, false)]
    [InlineData(366, false)]
    public void Goals_IsValid(int days, bool expected)
        => Assert.Equal(expected, HabitGoals.IsValid(days));

    [Theory]
    [InlineData(-5, 1)]
    [InlineData(0, 1)]
    [InlineData(45, 45)]
    [InlineData(999, 365)]
    public void Goals_Clamp(int input, int expected)
        => Assert.Equal(expected, HabitGoals.Clamp(input));

    [Fact]
    public void Goals_DefaultIsInsideRange()
        => Assert.True(HabitGoals.IsValid(HabitGoals.Default));

    // ---- Сортировка ----
    [Fact]
    public void Sort_NotDoneFirst_ThenStreak_ThenName()
    {
        var done = TestData.Habit("Сон", current: 9, last: Today);
        var low = TestData.Habit("Аква", current: 2, last: Today.AddDays(-1));
        var high = TestData.Habit("бег", current: 9, last: Today.AddDays(-1));

        var sorted = HabitSorter.Sort(new[] { done, low, high }, Today);

        Assert.Equal(new[] { "бег", "Аква", "Сон" }, sorted.Select(h => h.Name));
    }

    [Fact]
    public void Sort_DoesNotModifyInput()
    {
        var input = new List<Habit> { TestData.Habit("Я"), TestData.Habit("А") };
        var copy = input.ToList();
        HabitSorter.Sort(input, Today);
        Assert.Equal(copy, input);
    }

    // ---- Статистика ----
    [Fact]
    public void Statistics_EmptyList_AllZeros()
    {
        var stats = HabitStatisticsCalculator.Calculate(Array.Empty<Habit>(), Today);
        Assert.Equal(0, stats.TotalHabits);
        Assert.Equal(0, stats.AverageProgressPercent);
        Assert.Empty(stats.Rows);
    }

    [Fact]
    public void Statistics_MixedHabits_CountsCorrectly()
    {
        var habits = new[]
        {
            TestData.Habit("A", goal: 21, current: 7,  best: 7,  last: Today),
            TestData.Habit("B", goal: 21, current: 21, best: 21, last: Today),
            TestData.Habit("C", goal: 21, current: 5,  best: 12, last: Today.AddDays(-5)),
        };

        var stats = HabitStatisticsCalculator.Calculate(habits, Today);

        Assert.Equal(3, stats.TotalHabits);
        Assert.Equal(2, stats.DoneToday);
        Assert.Equal(1, stats.GoalsReached);
        Assert.Equal(44.4, stats.AverageProgressPercent, precision: 1);
        Assert.Equal(21, stats.LongestCurrentStreak);
        Assert.Equal(21, stats.LongestEverStreak);
        Assert.Equal(new[] { "B", "A", "C" }, stats.Rows.Select(r => r.Name));
    }

    [Fact]
    public void Statistics_CustomGoal_CountsCorrectly()
    {
        var habits = new[] { TestData.Habit("A", goal: 45, current: 45, best: 45, last: Today) };
        var stats = HabitStatisticsCalculator.Calculate(habits, Today);
        Assert.Equal(1, stats.GoalsReached);
        Assert.Equal(100, stats.AverageProgressPercent);
    }

    [Fact]
    public void Statistics_OneOfThree_RoundedToOneDecimal()
    {
        var habits = new[]
        {
            TestData.Habit("A", goal: 3, current: 1, last: Today),
            TestData.Habit("B", goal: 3),
            TestData.Habit("C", goal: 3),
        };
        var stats = HabitStatisticsCalculator.Calculate(habits, Today);
        Assert.Equal(11.1, stats.AverageProgressPercent, precision: 1);
    }

    [Fact]
    public void Statistics_Null_Throws()
        => Assert.Throws<ArgumentNullException>(
            () => HabitStatisticsCalculator.Calculate(null!, Today));
}