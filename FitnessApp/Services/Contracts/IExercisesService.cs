using FitnessApp.ViewModels;

namespace FitnessApp.Services.Contracts;

public interface IExercisesService
{
    Task<IEnumerable<AddWorkoutExercise>> GetExercises();
}