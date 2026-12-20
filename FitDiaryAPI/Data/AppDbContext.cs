using FitnessDiaryAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessDiaryAPI.Data;

public class AppDbContext : DbContext
{
    // контекст получает настройки через di
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<MuscleGroup> MuscleGroups => Set<MuscleGroup>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<Workout> Workouts => Set<Workout>();
    public DbSet<WorkoutExercise> WorkoutExercises => Set<WorkoutExercise>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        // MuscleGroup 1 - много Exercise
        modelBuilder.Entity<Exercise>()
            .HasOne(e => e.MuscleGroup)
            .WithMany(m => m.Exercises)
            .HasForeignKey(e => e.MuscleGroupId)
            .OnDelete(DeleteBehavior.Restrict); // нельзя удалить группу, пока есть упражнения

        // Workout 1 - много  WorkoutExercise (при удалении тренировки удаляются ее записи)
        modelBuilder.Entity<WorkoutExercise>()
            .HasOne(we => we.Workout)
            .WithMany(w => w.WorkoutExercises)
            .HasForeignKey(we => we.WorkoutId)
            .OnDelete(DeleteBehavior.Cascade);

        // Exercise 1 - много WorkoutExercise
        // вместе с предыдущей связью образует многие ко многим Workout - Exercise
        modelBuilder.Entity<WorkoutExercise>()
            .HasOne(we => we.Exercise)
            .WithMany(e => e.WorkoutExercises)
            .HasForeignKey(we => we.ExerciseId)
            .OnDelete(DeleteBehavior.Restrict);

        // одно и то же упражнение не должно дублироваться внутри одной тренировки
        modelBuilder.Entity<WorkoutExercise>()
            .HasIndex(we => new { we.WorkoutId, we.ExerciseId })
            .IsUnique();

        modelBuilder.Entity<WorkoutExercise>()
            .Property(we => we.Weight)
            .HasPrecision(6, 2);
    }
}