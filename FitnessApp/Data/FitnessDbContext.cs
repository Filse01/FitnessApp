using System.Reflection;
using FitnessApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Data;

public class FitnessDbContext : IdentityDbContext<ApplicationUser>
{
    public FitnessDbContext(DbContextOptions<FitnessDbContext> options)
        : base(options)
    {
        
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        
    }
    public DbSet<Exercises> Exercises { get; set; }
    public DbSet<Workouts> Workouts { get; set; }
    public DbSet<WorkoutExercises> WorkoutExercises { get; set; }
}