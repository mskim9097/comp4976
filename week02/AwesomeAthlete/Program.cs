using AwesomeAthlete.Domain.Athletes;

var athlete = Athlete.Create(
    firstName: "Maya",
    lastName: "Chen",
    dateOfBirth: new DateOnly(2001, 4, 18),
    sport: "Track and Field",
    nationality: "ca");

var teamMembership = new AthleteTeamMembership
{
    AthleteId = athlete.Id,
    TeamId = Guid.NewGuid(),
    JoinedOn = new DateOnly(2024, 9, 1)
};

var today = DateOnly.FromDateTime(DateTime.UtcNow);

Console.WriteLine("Awesome Athlete");
Console.WriteLine("----------------");
Console.WriteLine($"Name: {athlete.DisplayName}");
Console.WriteLine($"Sport: {athlete.Sport}");
Console.WriteLine($"Nationality: {athlete.Nationality}");
Console.WriteLine($"Date of birth: {athlete.DateOfBirth:yyyy-MM-dd}");
Console.WriteLine($"Age: {athlete.GetAge(today)}");
Console.WriteLine($"Status: {athlete.Status}");
Console.WriteLine($"Team joined: {teamMembership.JoinedOn:yyyy-MM-dd}");

athlete.Suspend();
Console.WriteLine($"Updated status: {athlete.Status}");
