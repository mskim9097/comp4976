namespace Bcit;

public partial class Student : Person, IActivities
{
    public int ID { get; set; }
    public string? School { get; set; }

    public string Participate()
    {
        return $"{FirstName} {LastName} is participating in an activity at {School}.";
    }
};
