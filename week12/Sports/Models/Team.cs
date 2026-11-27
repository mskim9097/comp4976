using System.ComponentModel.DataAnnotations;

namespace Sports.Models;

public class Team
{
    [Key]
    [Required(ErrorMessage = "Team name is required")]
    [MaxLength(30, ErrorMessage = "Team name cannot exceed 30 characters")]
    [Display(Name = "Team Name")]
    public string? TeamName { get; set; }

    [Required(ErrorMessage = "City is required")]
    [StringLength(50, ErrorMessage = "City cannot exceed 50 characters")]
    [Display(Name = "City")]
    public string? City { get; set; }

    public List<Player>? Players { get; set; }
}
