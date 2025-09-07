using System.ComponentModel.DataAnnotations;

namespace FitnessApp.Models;

public class Workouts
{
    [Required]
    [Key]
    public Guid Id { get; set; }
    [Required]
    public string Name { get; set; } = null!;
    public DateTime Created { get; set; }
    public virtual ICollection<WorkoutExercises> Exercises { get; set; } = new List<WorkoutExercises>();
    public ApplicationUser User {get; set;}
}