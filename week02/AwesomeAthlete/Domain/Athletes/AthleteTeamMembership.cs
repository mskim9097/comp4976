namespace AwesomeAthlete.Domain.Athletes;

/// <summary>
/// Represents an athlete's membership in a team over a period of time.
/// </summary>
public sealed class AthleteTeamMembership
{
    /// <summary>
    /// Gets the identifier of the athlete.
    /// </summary>
    public required Guid AthleteId { get; init; }

    /// <summary>
    /// Gets the identifier of the team.
    /// </summary>
    public required Guid TeamId { get; init; }

    /// <summary>
    /// Gets the date on which the athlete joined the team.
    /// </summary>
    public required DateOnly JoinedOn { get; init; }

    /// <summary>
    /// Gets the date on which the athlete left the team, if applicable.
    /// </summary>
    public DateOnly? LeftOn { get; private set; }

    /// <summary>
    /// Records the athlete's departure from the team.
    /// </summary>
    /// <param name="date">The date on which the athlete left.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the leave date precedes the join date.
    /// </exception>
    public void Leave(DateOnly date)
    {
        if (date < JoinedOn)
        {
            throw new ArgumentOutOfRangeException(
                nameof(date),
                "Leave date cannot precede the join date.");
        }

        LeftOn = date;
    }
}
