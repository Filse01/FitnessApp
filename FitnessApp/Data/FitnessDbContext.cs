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

        // Configure the relationship between Workout and Exercise.
        // A Workout can have many Exercises.
        modelBuilder.Entity<Workouts>()
            .HasMany(w => w.Exercises)
            .WithOne(e => e.Workout)
            .HasForeignKey(e => e.WorkoutId);
    }
    public DbSet<Exercises> Exercises { get; set; }
    public DbSet<Workouts> Workouts { get; set; }
    public DbSet<WorkoutExercises> WorkoutExercises { get; set; }
}