using System.ComponentModel.DataAnnotations;

namespace FitnessDiaryAPI.DTO;

public class MuscleGroupDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class CreateMuscleGroupDTO
{
    [Required(ErrorMessage = "Поле 'Name' обязательно для заполнения.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Длина названия от 2 до 100 символов.")]
    public string Name { get; set; } = string.Empty;
}