using System.ComponentModel.DataAnnotations;

namespace FitnessDiaryAPI.DTO;

public class WorkoutDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public int DurationMinutes { get; set; }
    public string? Notes { get; set; }
}

public class CreateWorkoutDTO
{
    [Required(ErrorMessage = "Поле 'Title' обязательно для заполнения.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Длина названия от 2 до 150 символов.")]
    public string Title { get; set; } = string.Empty;

    public DateOnly Date { get; set; }

    [Range(1, 1440, ErrorMessage = "Длительность тренировки от 1 до 1440 минут.")]
    public int DurationMinutes { get; set; }

    [MaxLength(500, ErrorMessage = "Заметка не длиннее 500 символов.")]
    public string? Notes { get; set; }
}