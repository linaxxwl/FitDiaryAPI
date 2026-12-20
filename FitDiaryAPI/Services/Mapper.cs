using FitnessDiaryAPI.DTO;
using FitnessDiaryAPI.Models;

namespace FitnessDiaryAPI.Services;

public static class Mapper
{
    //  MuscleGroup 
    public static MuscleGroupDTO ToDTO(this MuscleGroup m) => new MuscleGroupDTO()
    {
        Id = m.Id,
        Name = m.Name,
    };

    public static MuscleGroup ToModel(this CreateMuscleGroupDTO dto) => new MuscleGroup()
    {
        Name = dto.Name,
    };

    public static void UpdateFrom(this MuscleGroup m, CreateMuscleGroupDTO dto)
    {
        m.Name = dto.Name;
    }

    //Exercise
    public static ExerciseDTO ToDTO(this Exercise e) => new ExerciseDTO()
    {
        Id = e.Id,
        Name = e.Name,
        Description = e.Description,
        MuscleGroupId = e.MuscleGroupId,
    };

    public static Exercise ToModel(this CreateExerciseDTO dto) => new Exercise()
    {
        Name = dto.Name,
        Description = dto.Description,
        MuscleGroupId = dto.MuscleGroupId,
    };

    public static void UpdateFrom(this Exercise e, CreateExerciseDTO dto)
    {
        e.Name = dto.Name;
        e.Description = dto.Description;
        e.MuscleGroupId = dto.MuscleGroupId;
    }

    // Workout 
    public static WorkoutDTO ToDTO(this Workout w) => new WorkoutDTO()
    {
        Id = w.Id,
        Title = w.Title,
        Date = w.Date,
        DurationMinutes = w.DurationMinutes,
        Notes = w.Notes,
    };

    public static Workout ToModel(this CreateWorkoutDTO dto) => new Workout()
    {
        Title = dto.Title,
        Date = dto.Date,
        DurationMinutes = dto.DurationMinutes,
        Notes = dto.Notes,
    };

    public static void UpdateFrom(this Workout w, CreateWorkoutDTO dto)
    {
        w.Title = dto.Title;
        w.Date = dto.Date;
        w.DurationMinutes = dto.DurationMinutes;
        w.Notes = dto.Notes;
    }

    //  WorkoutExercise 
    public static WorkoutExerciseDTO ToDTO(this WorkoutExercise we) => new WorkoutExerciseDTO()
    {
        Id = we.Id,
        WorkoutId = we.WorkoutId,
        ExerciseId = we.ExerciseId,
        Sets = we.Sets,
        Reps = we.Reps,
        Weight = we.Weight,
    };

    public static WorkoutExercise ToModel(this CreateWorkoutExerciseDTO dto) => new WorkoutExercise()
    {
        WorkoutId = dto.WorkoutId,
        ExerciseId = dto.ExerciseId,
        Sets = dto.Sets,
        Reps = dto.Reps,
        Weight = dto.Weight,
    };

    public static void UpdateFrom(this WorkoutExercise we, CreateWorkoutExerciseDTO dto)
    {
        we.WorkoutId = dto.WorkoutId;
        we.ExerciseId = dto.ExerciseId;
        we.Sets = dto.Sets;
        we.Reps = dto.Reps;
        we.Weight = dto.Weight;
    }
}