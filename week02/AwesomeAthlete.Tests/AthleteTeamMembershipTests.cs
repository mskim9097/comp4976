using AwesomeAthlete.Domain.Athletes;
using Xunit;

namespace AwesomeAthlete.Tests;

public sealed class AthleteTeamMembershipTests
{
    [Fact]
    public void Leave_OnOrAfterJoinDate_RecordsLeaveDate()
    {
        var membership = new AthleteTeamMembership
        {
            AthleteId = Guid.NewGuid(),
            TeamId = Guid.NewGuid(),
            JoinedOn = new DateOnly(2024, 9, 1)
        };

        membership.Leave(new DateOnly(2025, 3, 15));

        Assert.Equal(new DateOnly(2025, 3, 15), membership.LeftOn);
    }

    [Fact]
    public void Leave_OnJoinDate_RecordsLeaveDate()
    {
        var joinedOn = new DateOnly(2024, 9, 1);
        var membership = new AthleteTeamMembership
        {
            AthleteId = Guid.NewGuid(),
            TeamId = Guid.NewGuid(),
            JoinedOn = joinedOn
        };

        membership.Leave(joinedOn);

        Assert.Equal(joinedOn, membership.LeftOn);
    }

    [Fact]
    public void Leave_BeforeJoinDate_ThrowsArgumentOutOfRangeException()
    {
        var membership = new AthleteTeamMembership
        {
            AthleteId = Guid.NewGuid(),
            TeamId = Guid.NewGuid(),
            JoinedOn = new DateOnly(2024, 9, 1)
        };

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            membership.Leave(new DateOnly(2024, 8, 31)));

        Assert.Equal("date", exception.ParamName);
        Assert.Null(membership.LeftOn);
    }
}
