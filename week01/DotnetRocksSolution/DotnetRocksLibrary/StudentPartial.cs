namespace Bcit;

public partial class Student
{
    public DateTime StartDate { get; set; }

    public override string ToString()
    {
        return $"Student: {FirstName} {LastName}, School: {School}, Start Date: {StartDate.ToShortDateString()}";
    }

}