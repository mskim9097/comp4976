using System;
using System.ComponentModel.DataAnnotations;

namespace BlazorEF.Models;

public class Student
{
    public int StudentId { get; set; }

    [Required(ErrorMessage = "You must enter first name.")]
    public String? FirstName { get; set; }

    [Required(ErrorMessage = "You must enter last name.")]
    public String? LastName { get; set; }

    [Required(ErrorMessage = "You must enter school.")]
    public String? School { get; set; }

    [Required(ErrorMessage = "You must enter gender.")]
    public String? Gender { get; set; }

    public DateOnly? DateOfBirth { get; set; }
}
