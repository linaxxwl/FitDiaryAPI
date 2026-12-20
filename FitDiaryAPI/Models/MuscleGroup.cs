using System.ComponentModel.DataAnnotations;

namespace FitnessDiaryAPI.Models;

/// <summary>Группа мышц: грудь, спина, ноги и тд</summary>
public class MuscleGroup
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    // связь один ко многим (одна группа мышц - много упражнений)
    public List<Exercise> Exercises { get; set; } = new();
}