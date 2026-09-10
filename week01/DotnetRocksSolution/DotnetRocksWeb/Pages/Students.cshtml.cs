using Bcit;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DotnetRocksWeb.Pages;

public class StudentsModel : PageModel
{
    public List<Student> Students { get; } =
    [
        new()
        {
            ID = 1,
            FirstName = "John",
            LastName = "Doe",
            School = "BCIT",
            StartDate = new DateTime(2020, 9, 1)
        },
        new()
        {
            ID = 2,
            FirstName = "Jane",
            LastName = "Doe",
            School = "SFU",
            StartDate = new DateTime(2021, 9, 1)
        },
        new()
        {
            ID = 3,
            FirstName = "Min",
            LastName = "Kim",
            School = "BCIT",
            StartDate = new DateTime(2024, 9, 1)
        }
    ];

    public void OnGet()
    {
    }
}
