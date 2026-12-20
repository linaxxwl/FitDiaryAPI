using System.ComponentModel.DataAnnotations;

namespace FitnessDiaryAPI.Models;

/// <summary>конкретная тренировка пользователя</summary>
public class Workout
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    public DateOnly Date { get; set; }

    public int DurationMinutes { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    // упражнения выполненные в этой тренировке
    public List<WorkoutExercise> WorkoutExercises { get; set; } = new();
}