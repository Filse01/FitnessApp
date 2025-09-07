using FitnessApp.Data;
using FitnessApp.Models;
using FitnessApp.Services.Contracts;
using FitnessApp.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Services;

public class WorkoutService :  IWorkoutService
{
    private UserManager<ApplicationUser> _userManager;
    private FitnessDbContext _context;

    public WorkoutService(UserManager<ApplicationUser> userManager, FitnessDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    public async Task<IEnumerable<IndexWorkoutViewModel>> GetAllWorkouts(string? userId)
    {
        if (!string.IsNullOrEmpty(userId))
        {
            var workouts = await _context.Workouts.Include(w => w.Exercises).Select(w => new IndexWorkoutViewModel
            {
                Name = w.Name,
                Created = w.Created,
                Exercises = w.Exercises,
            })
            .ToListAsync();
            return workouts;
        }
        return null;
    }

    public async Task<bool> AddWorkout(string userId, AddWorkoutInputModel model)
    {
        bool opResult = false;
        var user = await _userManager.FindByIdAsync(userId);
        if (user != null)
        {
            Workouts workout = new Workouts()
            {
                Id = Guid.NewGuid(),
                Created = DateTime.Now,
                Name = model.Name,
                Exercises = model.Exercises,
                User = user,
            };
            _context.Workouts.Add(workout);
            await _context.SaveChangesAsync();
        }
        opResult = true;
        return opResult;
    }
}