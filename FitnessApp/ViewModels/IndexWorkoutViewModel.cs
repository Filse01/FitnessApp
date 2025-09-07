using FitnessApp.Models;

namespace FitnessApp.ViewModels;

public class IndexWorkoutViewModel
{
    public string Name { get; set; }
    public DateTime Created { get; set; }
    public virtual ICollection<WorkoutExercises> Exercises { get; set; } = new List<WorkoutExercises>();
}