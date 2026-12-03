using System.Globalization;
using HabitTracker.Core;

namespace HabitTracker.Tests;

public class HabitRulesTests
{
    private static DateTime D(string text) => DateTime.Parse(text, CultureInfo.InvariantCulture);

    
    [Theory]
    [InlineData(null,         "2027-03-10", 0,  0,  21, 1,  1,  MarkOutcome.Completed)]         // S1
    [InlineData("2027-03-09", "2027-03-10", 3,  5,  21, 4,  5,  MarkOutcome.Completed)]         // S2
    [InlineData("2027-03-10", "2027-03-10", 3,  5,  21, 3,  5,  MarkOutcome.AlreadyDoneToday)] // S3
    [InlineData("2027-03-08", "2027-03-10", 7,  7,  21, 1,  7,  MarkOutcome.Completed)]         // S4
    [InlineData("2027-01-31", "2027-02-01", 4,  5,  21, 5,  5,  MarkOutcome.Completed)]         // S6
    [InlineData("2028-02-28", "2028-02-29", 2,  5,  21, 3,  5,  MarkOutcome.Completed)]         // S7
    [InlineData("2028-02-29", "2028-03-01", 2,  5,  21, 3,  5,  MarkOutcome.Completed)]         // S8
    [InlineData("2026-12-31", "2027-01-01", 9,  9,  21, 10, 10, MarkOutcome.Completed)]         // S9
    [InlineData("2027-03-09", "2027-03-10", 20, 20, 21, 21, 21, MarkOutcome.GoalReached)]       // S10
    [InlineData("2027-03-09", "2027-03-10", 21, 21, 21, 22, 22, MarkOutcome.Completed)]         // S11
    [InlineData("2027-03-09", "2027-03-10", 4,  4,  5,  5,  5,  MarkOutcome.GoalReached)]       // S12
    public void ApplyMark_Scenarios(string? last, string today, int current, int best, int goal,
        int expectedCurrent, int expectedBest, MarkOutcome expectedOutcome)
    {
        // Arrange
        var habit = TestData.Habit(goal: goal, current: current, best: best,
            last: last is null ? null : D(last));

        // Act
        var outcome = HabitRules.ApplyMark(habit, D(today));

        // Assert
        Assert.Equal(expectedOutcome, outcome);
        Assert.Equal(expectedCurrent, habit.CurrentStreak);
        Assert.Equal(expectedBest, habit.BestStreak);
    }

    [Fact]
    public void ApplyMark_ClockMovedBack_ThrowsAndKeepsData()   // S5
    {
        var habit = TestData.Habit(current: 3, best: 5, last: D("2027-03-11"));

        var ex = Assert.Throws<HabitException>(() => HabitRules.ApplyMark(habit, D("2027-03-10")));

        Assert.Equal(HabitErrorKind.ClockMovedBack, ex.Kind);
        Assert.Equal(3, habit.CurrentStreak);
        Assert.Equal(5, habit.BestStreak);
        Assert.Equal(D("2027-03-11"), habit.LastCompletedDate);
    }

    
    [Theory]
    [InlineData(null,         0,  0,  false)]  
    [InlineData("2027-03-10", 5,  5,  false)]  
    [InlineData("2027-03-09", 5,  5,  false)]  
    [InlineData("2027-03-08", 5,  0,  true)]   
    [InlineData("2027-01-01", 12, 0,  true)]   
    public void EffectiveStreak_Scenarios(string? last, int current, int expected, bool expectedBroken)
    {
        var habit = TestData.Habit(current: current, best: current,
            last: last is null ? null : D(last));

        Assert.Equal(expected, HabitRules.EffectiveStreak(habit, TestData.Today));
        Assert.Equal(expectedBroken, HabitRules.IsStreakBroken(habit, TestData.Today));
    }

    [Theory]
    [InlineData(0, 21, 0.0)]
    [InlineData(7, 21, 0.333)]
    [InlineData(21, 21, 1.0)]
    [InlineData(25, 21, 1.0)]     
    [InlineData(7, 7, 1.0)]      
    [InlineData(100, 100, 1.0)]   
    [InlineData(0, 7, 0.0)]
    [InlineData(3, 0, 0.0)]       
    public void Progress_Clamped(int streak, int goal, double expected)
        => Assert.Equal(expected, HabitRules.Progress(streak, goal), precision: 3);
}