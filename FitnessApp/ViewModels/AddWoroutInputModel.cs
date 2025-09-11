using System.ComponentModel.DataAnnotations;
using FitnessApp.Models;

namespace FitnessApp.ViewModels;

public class AddWorkoutInputModel
{
    [Required]
    public string Name { get; set; } = null!;
    public DateTime Created { get; set; }
    public virtual List<WorkoutExercises> Exercises { get; set; } = new List<WorkoutExercises>();
    public IEnumerable<AddWorkoutExercise>? ExercisesList {get; set;}
    public ApplicationUser User {get; set;}
}