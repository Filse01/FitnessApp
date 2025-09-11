using FitnessApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitnessApp.Data.Configuration;

public class ExercisesConfig :  IEntityTypeConfiguration<Exercises>
{
    public void Configure(EntityTypeBuilder<Exercises> builder)
    {
        builder
            .Property(e => e.MuscleGroup)
            .HasConversion<string>();
    }
}