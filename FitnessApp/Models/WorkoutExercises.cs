using System.ComponentModel.DataAnnotations;

namespace FitnessApp.Models;

public class WorkoutExercises
{
    [Key]
    public int Id { get; set; }
        
    [Required]
    public string Name { get; set; } = string.Empty;

    [Range(1, 100)]
    public int Sets { get; set; }

    [Range(1, 200)]
    public int Reps { get; set; }

    // Foreign key to link back to the Workout
    public Guid WorkoutId { get; set; }
    public virtual Workouts? Workout { get; set; }
}