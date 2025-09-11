using FitnessApp.Models;
using FitnessApp.Services.Contracts;
using FitnessApp.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FitnessApp.Controllers;

public class WorkoutController : BaseController
{
    private readonly IWorkoutService _workoutService;
    private readonly IExercisesService _exercisesService;
    public WorkoutController(IWorkoutService workoutService,  IExercisesService exercisesService)
    {
        _workoutService = workoutService;
        _exercisesService = exercisesService;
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
        AddWorkoutInputModel model = new AddWorkoutInputModel()
        {
            ExercisesList = await this._exercisesService.GetExercises(),
            Exercises = new List<WorkoutExercises> { new WorkoutExercises() },
        };
        return View(model);
    }
    [HttpPost]
    public async Task<IActionResult> AddWorkout(AddWorkoutInputModel model)
    {
        var userId = GetUserId();
        if (!this.ModelState.IsValid)
        {
            return View(model);
        }
        bool addResult = await _workoutService.AddWorkout(userId, model);
        
        if (addResult == false)
        {
            return View(model);
        }
        return RedirectToAction("Index");
    }
}