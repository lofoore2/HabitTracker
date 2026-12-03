using HabitTracker.Core;

namespace HabitTracker.Tests.Doubles;

public class FakeClock : IClock
{
    public DateTime Today { get; set; } = TestData.Today;
}