using FitnessApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitnessApp.Data.Configuration;

public class WorkoutConfig : IEntityTypeConfiguration<Workouts>
{
    public void Configure(EntityTypeBuilder<Workouts> builder)
    {
        builder
            .HasMany(w => w.Exercises)
            .WithOne(e => e.Workout)
            .HasForeignKey(e => e.WorkoutId);
    }
}