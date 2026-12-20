using FitnessDiaryAPI.Models;

namespace FitnessDiaryAPI.Repositories;

public interface IUnitOfWork
{
    IRepository<MuscleGroup> MuscleGroups { get; }
    IRepository<Exercise> Exercises { get; }
    IRepository<Workout> Workouts { get; }
    IRepository<WorkoutExercise> WorkoutExercises { get; }
    Task SaveChangesAsync();
}