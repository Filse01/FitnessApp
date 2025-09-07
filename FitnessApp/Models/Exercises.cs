using System.ComponentModel.DataAnnotations;
using FitnessApp.Models.Enumerations;

namespace FitnessApp.Models;

public class Exercises
{
    [Required]
    [Key]
    public Guid Id { get; set; }
    [Required]
    public string Name { get; set; } =  null!;
    [Required]
    public string Description { get; set; } = null!;
    [Required]
    public MuscleGroups MuscleGroup { get; set; }
    public string? ImageUrl { get; set; }
    public string? VideoUrl { get; set; }
    [Required]
    public string Instructions { get; set; } = null!;
}