using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sports.Models;

public class Player
{
    [Display(Name = "Player ID")]
    public int PlayerId { get; set; }

    [Required(ErrorMessage = "First name is required")]
    [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
    [Display(Name = "First Name")]
    public string? FirstName { get; set; }

    [Required(ErrorMessage = "Last name is required")]
    [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
    [Display(Name = "Last Name")]
    public string? LastName { get; set; }

    [Required(ErrorMessage = "Position is required")]
    [StringLength(30, ErrorMessage = "Position cannot exceed 30 characters")]
    [Display(Name = "Position")]
    public string? Position { get; set; }

    [Required(ErrorMessage = "Team name is required")]
    [Display(Name = "Team Name")]
    public string? TeamName { get; set; }

    [ForeignKey("TeamName")]
    [Display(Name = "Team")]
    public Team? Team { get; set; }
}
