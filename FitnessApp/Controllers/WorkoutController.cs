using FitnessApp.Services.Contracts;
using FitnessApp.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FitnessApp.Controllers;

public class WorkoutController : BaseController
{
    private readonly IWorkoutService _workoutService;

    public WorkoutController(IWorkoutService workoutService)
    {
        _workoutService = workoutService;
    }
    // GET
    public async Task<IActionResult> Index()
    {
        var userId = GetUserId();
        var workouts= await _workoutService.GetAllWorkouts(userId);
        return View(workouts);
    }
    [HttpGet]
    public async Task<IActionResult> AddWorkout()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> AddWorkout(AddWorkoutInputModel model)
    {
        var userId = GetUserId();
        bool addResult = await _workoutService.AddWorkout(userId, model);
        if (addResult == false)
        {
            return View(model);
        }
        return RedirectToAction("Index");
    }
}