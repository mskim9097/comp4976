namespace AwesomeAthlete.Domain.Athletes;

/// <summary>
/// Represents an athlete and the athlete's current lifecycle state.
/// </summary>
public sealed class Athlete
{
    private Athlete(
        Guid id,
        string firstName,
        string lastName,
        DateOnly dateOfBirth,
        string sport,
        string? nationality)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dateOfBirth;
        Sport = sport;
        Nationality = nationality;
        Status = AthleteStatus.Active;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Gets the unique identifier for the athlete.
    /// </summary>
    public Guid Id { get; }

    /// <summary>
    /// Gets the athlete's first name.
    /// </summary>
    public string FirstName { get; private set; }

    /// <summary>
    /// Gets the athlete's last name.
    /// </summary>
    public string LastName { get; private set; }

    /// <summary>
    /// Gets the athlete's date of birth.
    /// </summary>
    public DateOnly DateOfBirth { get; }

    /// <summary>
    /// Gets the athlete's primary sport.
    /// </summary>
    public string Sport { get; private set; }

    /// <summary>
    /// Gets the athlete's two-letter country code, when available.
    /// </summary>
    public string? Nationality { get; private set; }

    /// <summary>
    /// Gets the athlete's current lifecycle status.
    /// </summary>
    public AthleteStatus Status { get; private set; }

    /// <summary>
    /// Gets the timestamp when the athlete was created.
    /// </summary>
    public DateTimeOffset CreatedAt { get; }

    /// <summary>
    /// Gets the athlete's display name.
    /// </summary>
    public string DisplayName => $"{FirstName} {LastName}";

    /// <summary>
    /// Creates an active athlete after validating the supplied profile data.
    /// </summary>
    /// <param name="firstName">The athlete's first name.</param>
    /// <param name="lastName">The athlete's last name.</param>
    /// <param name="dateOfBirth">The athlete's date of birth.</param>
    /// <param name="sport">The athlete's primary sport.</param>
    /// <param name="nationality">An optional two-letter country code.</param>
    /// <returns>A newly created active athlete.</returns>
    /// <exception cref="ArgumentException">
    /// Thrown when a required text value is empty or whitespace.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the date of birth is in the future.
    /// </exception>
    public static Athlete Create(
        string firstName,
        string lastName,
        DateOnly dateOfBirth,
        string sport,
        string? nationality = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName);
        ArgumentException.ThrowIfNullOrWhiteSpace(sport);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        if (dateOfBirth > today)
        {
            throw new ArgumentOutOfRangeException(
                nameof(dateOfBirth),
                "Date of birth cannot be in the future.");
        }

        return new Athlete(
            Guid.NewGuid(),
            firstName.Trim(),
            lastName.Trim(),
            dateOfBirth,
            sport.Trim(),
            string.IsNullOrWhiteSpace(nationality)
                ? null
                : nationality.Trim().ToUpperInvariant());
    }

    /// <summary>
    /// Calculates the athlete's age on a specified date.
    /// </summary>
    /// <param name="today">The date on which to calculate the age.</param>
    /// <returns>The athlete's age in complete years.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the supplied date is before the athlete's date of birth.
    /// </exception>
    public int GetAge(DateOnly today)
    {
        if (today < DateOfBirth)
        {
            throw new ArgumentOutOfRangeException(
                nameof(today),
                "Age cannot be calculated before the date of birth.");
        }

        var age = today.Year - DateOfBirth.Year;

        if (DateOfBirth > today.AddYears(-age))
        {
            age--;
        }

        return age;
    }

    /// <summary>
    /// Marks the athlete as retired.
    /// </summary>
    public void Retire() => Status = AthleteStatus.Retired;

    /// <summary>
    /// Marks the athlete as suspended.
    /// </summary>
    public void Suspend() => Status = AthleteStatus.Suspended;

    /// <summary>
    /// Marks the athlete as active.
    /// </summary>
    public void Activate() => Status = AthleteStatus.Active;
}

/// <summary>
/// Defines the lifecycle states of an athlete.
/// </summary>
public enum AthleteStatus
{
    /// <summary>
    /// The athlete is currently active.
    /// </summary>
    Active,

    /// <summary>
    /// The athlete is temporarily suspended.
    /// </summary>
    Suspended,

    /// <summary>
    /// The athlete has retired.
    /// </summary>
    Retired
}
