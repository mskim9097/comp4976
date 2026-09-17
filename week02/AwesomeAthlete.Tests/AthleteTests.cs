using AwesomeAthlete.Domain.Athletes;
using Xunit;

namespace AwesomeAthlete.Tests;

public sealed class AthleteTests
{
    [Fact]
    public void Create_ValidProfile_NormalizesValuesAndStartsActive()
    {
        var before = DateTimeOffset.UtcNow;

        var athlete = Athlete.Create(
            " Maya ",
            " Chen ",
            new DateOnly(2001, 4, 18),
            " Track and Field ",
            "ca");

        var after = DateTimeOffset.UtcNow;

        Assert.NotEqual(Guid.Empty, athlete.Id);
        Assert.Equal("Maya", athlete.FirstName);
        Assert.Equal("Chen", athlete.LastName);
        Assert.Equal("Track and Field", athlete.Sport);
        Assert.Equal("CA", athlete.Nationality);
        Assert.Equal(AthleteStatus.Active, athlete.Status);
        Assert.Equal("Maya Chen", athlete.DisplayName);
        Assert.InRange(athlete.CreatedAt, before, after);
    }

    [Theory]
    [InlineData(null, "Chen", "Running")]
    [InlineData("Maya", null, "Running")]
    [InlineData("Maya", "Chen", null)]
    [InlineData("   ", "Chen", "Running")]
    [InlineData("Maya", "   ", "Running")]
    [InlineData("Maya", "Chen", "   ")]
    public void Create_MissingRequiredText_ThrowsArgumentException(
        string? firstName,
        string? lastName,
        string? sport)
    {
        Assert.ThrowsAny<ArgumentException>(() => Athlete.Create(
            firstName!,
            lastName!,
            new DateOnly(2001, 4, 18),
            sport!));
    }

    [Fact]
    public void Create_FutureDateOfBirth_ThrowsArgumentOutOfRangeException()
    {
        var futureDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => Athlete.Create(
            "Maya",
            "Chen",
            futureDate,
            "Running"));

        Assert.Equal("dateOfBirth", exception.ParamName);
    }

    [Theory]
    [InlineData(2000, 1, 1, 2025, 1, 1, 25)]
    [InlineData(2000, 1, 1, 2024, 12, 31, 24)]
    [InlineData(2000, 6, 15, 2025, 6, 14, 24)]
    [InlineData(2000, 6, 15, 2025, 6, 15, 25)]
    public void GetAge_OnSpecifiedDate_ReturnsCompleteYears(
        int birthYear,
        int birthMonth,
        int birthDay,
        int todayYear,
        int todayMonth,
        int todayDay,
        int expectedAge)
    {
        var athlete = Athlete.Create(
            "Maya",
            "Chen",
            new DateOnly(birthYear, birthMonth, birthDay),
            "Running");

        var age = athlete.GetAge(new DateOnly(todayYear, todayMonth, todayDay));

        Assert.Equal(expectedAge, age);
    }

    [Fact]
    public void GetAge_BeforeDateOfBirth_ThrowsArgumentOutOfRangeException()
    {
        var athlete = Athlete.Create("Maya", "Chen", new DateOnly(2000, 6, 15), "Running");

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            athlete.GetAge(new DateOnly(2000, 6, 14)));

        Assert.Equal("today", exception.ParamName);
    }

    [Theory]
    [InlineData(nameof(Athlete.Suspend), AthleteStatus.Suspended)]
    [InlineData(nameof(Athlete.Retire), AthleteStatus.Retired)]
    [InlineData(nameof(Athlete.Activate), AthleteStatus.Active)]
    public void StatusChange_InvokedTransition_UpdatesStatus(
        string transition,
        AthleteStatus expectedStatus)
    {
        var athlete = Athlete.Create("Maya", "Chen", new DateOnly(2000, 6, 15), "Running");

        switch (transition)
        {
            case nameof(Athlete.Suspend):
                athlete.Suspend();
                break;
            case nameof(Athlete.Retire):
                athlete.Retire();
                break;
            case nameof(Athlete.Activate):
                athlete.Activate();
                break;
        }

        Assert.Equal(expectedStatus, athlete.Status);
    }
}
