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


        // тест данные
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MuscleGroup>().HasData(
            new MuscleGroup { Id = 1, Name = "Грудь" },
            new MuscleGroup { Id = 2, Name = "Спина" },
            new MuscleGroup { Id = 3, Name = "Ноги" },
            new MuscleGroup { Id = 4, Name = "Плечи" },
            new MuscleGroup { Id = 5, Name = "Руки" });

        modelBuilder.Entity<Exercise>().HasData(
            new Exercise { Id = 1, Name = "Жим штанги лёжа", Description = "Базовое упражнение на грудные мышцы", MuscleGroupId = 1 },
            new Exercise { Id = 2, Name = "Тяга верхнего блока", Description = "Упражнение на широчайшие мышцы спины", MuscleGroupId = 2 },
            new Exercise { Id = 3, Name = "Приседания со штангой", Description = "Базовое упражнение на мышцы ног", MuscleGroupId = 3 },
            new Exercise { Id = 4, Name = "Жим гантелей сидя", Description = "Упражнение на передние и средние дельты", MuscleGroupId = 4 },
            new Exercise { Id = 5, Name = "Подъём штанги на бицепс", Description = "Изолирующее упражнение на бицепс", MuscleGroupId = 5 });

        modelBuilder.Entity<Workout>().HasData(
            new Workout { Id = 1, Title = "Грудь и руки", Date = new DateOnly(2026, 12, 1), DurationMinutes = 60, Notes = "Хорошее самочувствие" },
            new Workout { Id = 2, Title = "День спины", Date = new DateOnly(2026, 12, 3), DurationMinutes = 50, Notes = null },
            new Workout { Id = 3, Title = "День ног", Date = new DateOnly(2026, 12, 5), DurationMinutes = 70, Notes = "Тяжело, но выполнила план" },
            new Workout { Id = 4, Title = "Плечи", Date = new DateOnly(2026, 12, 8), DurationMinutes = 45, Notes = null },
            new Workout { Id = 5, Title = "Фулбади", Date = new DateOnly(2026, 12, 10), DurationMinutes = 80, Notes = "Тренировка на всё тело" });

        modelBuilder.Entity<WorkoutExercise>().HasData(
            new WorkoutExercise { Id = 1, WorkoutId = 1, ExerciseId = 1, Sets = 4, Reps = 8, Weight = 40m },
            new WorkoutExercise { Id = 2, WorkoutId = 1, ExerciseId = 5, Sets = 3, Reps = 12, Weight = 15m },
            new WorkoutExercise { Id = 3, WorkoutId = 2, ExerciseId = 2, Sets = 4, Reps = 10, Weight = 35m },
            new WorkoutExercise { Id = 4, WorkoutId = 3, ExerciseId = 3, Sets = 5, Reps = 5, Weight = 60m },
            new WorkoutExercise { Id = 5, WorkoutId = 4, ExerciseId = 4, Sets = 4, Reps = 10, Weight = 10m },
            new WorkoutExercise { Id = 6, WorkoutId = 5, ExerciseId = 3, Sets = 3, Reps = 8, Weight = 50m },
            new WorkoutExercise { Id = 7, WorkoutId = 5, ExerciseId = 1, Sets = 3, Reps = 8, Weight = 35m });
    }
}