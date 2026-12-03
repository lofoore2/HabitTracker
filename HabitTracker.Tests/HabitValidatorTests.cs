using HabitTracker.Core;

namespace HabitTracker.Tests;

public class HabitValidatorTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(2, false)]
    [InlineData(3, true)]
    [InlineData(50, true)]
    [InlineData(51, false)]
    public void Validate_NameLengthBoundaries(int length, bool valid)
    {
        var request = TestData.Request(name: new string('а', length));
        if (valid)
            HabitValidator.Validate(request);
        else
            Assert.Throws<HabitException>(() => HabitValidator.Validate(request));
    }

    [Theory]
    [InlineData(200, true)]
    [InlineData(201, false)]
    public void Validate_DescriptionLengthBoundaries(int length, bool valid)
    {
        var request = TestData.Request(description: new string('б', length));
        if (valid)
            HabitValidator.Validate(request);
        else
            Assert.Throws<HabitException>(() => HabitValidator.Validate(request));
    }

    
    [Theory]
    [InlineData(1, true)]
    [InlineData(5, true)]
    [InlineData(10, true)]
    [InlineData(21, true)]
    [InlineData(365, true)]
    [InlineData(0, false)]
    [InlineData(-3, false)]
    [InlineData(366, false)]
    public void Validate_GoalRange(int goal, bool valid)
    {
        var request = TestData.Request(goal: goal);
        if (valid)
            HabitValidator.Validate(request);
        else
            Assert.Throws<HabitException>(() => HabitValidator.Validate(request));
    }

    [Theory]
    [InlineData("нет_такой", "blue")]
    [InlineData("target", "нет_такого")]
    public void Validate_UnknownKeys_Rejected(string icon, string color)
        => Assert.Throws<HabitException>(() =>
            HabitValidator.Validate(TestData.Request(icon: icon, color: color)));

    [Fact]
    public void Validate_WhitespaceName_Rejected()
        => Assert.Throws<HabitException>(() => HabitValidator.Validate(TestData.Request(name: "    ")));

    [Theory]
    [InlineData("  Пить   воду ", "Пить воду")]
    [InlineData("Пить\tводу", "Пить воду")]
    [InlineData("   ", "")]
    [InlineData(null, "")]
    public void NormalizeName_CollapsesWhitespace(string? input, string expected)
        => Assert.Equal(expected, HabitValidator.NormalizeName(input));

    [Fact]
    public void Validate_ShortName_CarriesFieldError()
    {
        var ex = Assert.Throws<HabitException>(() =>
            HabitValidator.Validate(TestData.Request(name: "ab")));

        Assert.Equal(HabitErrorKind.ValidationFailed, ex.Kind);
        Assert.Equal(HabitTexts.NameTooShort, ex.FieldErrors["Name"]);
    }

    [Fact]
    public void Validate_BadGoal_CarriesFieldError()
    {
        var ex = Assert.Throws<HabitException>(() =>
            HabitValidator.Validate(TestData.Request(goal: 0)));

        Assert.Equal(HabitTexts.BadGoal, ex.FieldErrors["GoalDays"]);
    }
}