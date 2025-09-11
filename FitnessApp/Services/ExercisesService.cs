using FitnessApp.Data;
using FitnessApp.Services.Contracts;
using FitnessApp.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Services;

public class ExercisesService :  IExercisesService
{
    private FitnessDbContext  _context;

    public ExercisesService(FitnessDbContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<AddWorkoutExercise>> GetExercises()
    {
        IEnumerable<AddWorkoutExercise> exercises = await _context.Exercises
            .AsNoTracking()
            .Select(e => new AddWorkoutExercise
            {
                Id = e.Id,
                Name = e.Name,
            }).ToListAsync();
        return exercises;
    }
}