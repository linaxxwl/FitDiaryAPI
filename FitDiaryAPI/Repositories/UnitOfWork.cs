using FitnessDiaryAPI.Data;
using FitnessDiaryAPI.Models;

namespace FitnessDiaryAPI.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        MuscleGroups = new Repository<MuscleGroup>(_context);
        Exercises = new Repository<Exercise>(_context);
        Workouts = new Repository<Workout>(_context);
        WorkoutExercises = new Repository<WorkoutExercise>(_context);
    }

    public IRepository<MuscleGroup> MuscleGroups { get; }

    public IRepository<Exercise> Exercises { get; }

    public IRepository<Workout> Workouts { get; }

    public IRepository<WorkoutExercise> WorkoutExercises { get; }

    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}