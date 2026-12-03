namespace HabitTracker.Core;

public static class HabitRules
{
    
    public static MarkOutcome ApplyMark(Habit habit, DateTime today)
    {
        today = today.Date;
        DateTime? last = habit.LastCompletedDate;

        
        if (last.HasValue && last.Value.Date > today)
            throw new HabitException(HabitErrorKind.ClockMovedBack, HabitTexts.ClockBack);

        
        if (last.HasValue && last.Value.Date == today)
            return MarkOutcome.AlreadyDoneToday;

        
        if (last.HasValue && last.Value.Date == today.AddDays(-1))
            habit.CurrentStreak += 1;
        else
            habit.CurrentStreak = 1;

        habit.LastCompletedDate = today;

        
        if (habit.CurrentStreak > habit.BestStreak)
            habit.BestStreak = habit.CurrentStreak;

       
        return habit.CurrentStreak == habit.GoalDays
            ? MarkOutcome.GoalReached
            : MarkOutcome.Completed;
    }

    
    public static int EffectiveStreak(Habit habit, DateTime today)
    {
        if (!habit.LastCompletedDate.HasValue)
            return 0;

        DateTime last = habit.LastCompletedDate.Value.Date;
        DateTime t = today.Date;

        if (last > t)                              
            return habit.CurrentStreak;
        if (last == t || last == t.AddDays(-1))    
            return habit.CurrentStreak;
        return 0;                                 
    }

    public static bool IsStreakBroken(Habit habit, DateTime today)
    {
        if (!habit.LastCompletedDate.HasValue || habit.CurrentStreak == 0)
            return false;
        return habit.LastCompletedDate.Value.Date < today.Date.AddDays(-1);
    }

    public static bool IsDoneToday(Habit habit, DateTime today)
        => habit.LastCompletedDate.HasValue && habit.LastCompletedDate.Value.Date == today.Date;

    
    public static double Progress(int streak, int goalDays)
    {
        if (goalDays <= 0)
            return 0;
        double value = (double)streak / goalDays;
        return Math.Min(value, 1.0);
    }
}