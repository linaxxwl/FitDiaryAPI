using System.ComponentModel.DataAnnotations;

namespace FitnessDiaryAPI.Models;

/// <summary>Упражнение: жим лежа, приседания и тд</summary>
public class Exercise
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    //внешний ключ и навигационное свойство к группе мышц
    public int MuscleGroupId { get; set; }
    public MuscleGroup? MuscleGroup { get; set; }

    // упражнение может встречаться в разных тренировках
    public List<WorkoutExercise> WorkoutExercises { get; set; } = new();
}