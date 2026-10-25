#:project ./MyLibrary/MyLibrary.csproj

using MyLibrary;

var person = new Person
{
    FirstName = "John",
    LastName = "Doe",
    Email = "john.doe@example.com",
    DateOfBirth = new DateTime(1990, 1, 1)
};
Console.WriteLine($"Name: {person.FirstName} {person.LastName}");
Console.WriteLine($"Email: {person.Email}");
Console.WriteLine($"Date of Birth: {person.DateOfBirth.ToShortDateString()}");
