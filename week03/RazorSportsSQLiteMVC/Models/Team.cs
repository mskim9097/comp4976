using System.ComponentModel.DataAnnotations;

namespace RazorSports.Models;

public class Team
{
    [Key]
    [Display(Name = "Name")]
    public string? TeamName { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public string? HomeStadium { get; set; }



    public List<Player>? Players { get; set; }
}
