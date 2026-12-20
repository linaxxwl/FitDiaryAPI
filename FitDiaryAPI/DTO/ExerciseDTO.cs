using System.ComponentModel.DataAnnotations;

namespace FitnessDiaryAPI.DTO;

public class ExerciseDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int MuscleGroupId { get; set; }
}

public class CreateExerciseDTO
{
    [Required(ErrorMessage = "Поле 'Name' обязательно для заполнения.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Длина названия от 2 до 150 символов.")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Описание не длиннее 500 символов.")]
    public string? Description { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный 'MuscleGroupId'.")]
    public int MuscleGroupId { get; set; }
}