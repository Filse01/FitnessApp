using FitnessApp.Models;
using FitnessApp.ViewModels;

namespace FitnessApp.Services.Contracts;

public interface IWorkoutService
{
    Task<IEnumerable<IndexWorkoutViewModel>> GetAllWorkouts(string? userId);
    Task<bool> AddWorkout(string userId, AddWorkoutInputModel model); 
}