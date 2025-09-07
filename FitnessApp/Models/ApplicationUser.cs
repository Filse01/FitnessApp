using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace FitnessApp.Models;

public class ApplicationUser :  IdentityUser
{
    [Required]
    public string FirstName { get; set; } = null!;
    [Required]
    public string LastName { get; set; } =  null!;
    [Required]
    public DateTime Birthday { get; set; }
    [Required]
    public int Height  { get; set; }
    [Required]
    public int Weight { get; set; } 
}