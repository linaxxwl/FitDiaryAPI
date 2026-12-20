using System.ComponentModel.DataAnnotations;

namespace FitnessDiaryAPI.DTO;

public class WorkoutExerciseDTO
{
    public int Id { get; set; }
    public int WorkoutId { get; set; }
    public int ExerciseId { get; set; }
    public int Sets { get; set; }
    public int Reps { get; set; }
    public decimal Weight { get; set; }
}

public class CreateWorkoutExerciseDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный 'WorkoutId'.")]
    public int WorkoutId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный 'ExerciseId'.")]
    public int ExerciseId { get; set; }

    [Range(1, 100, ErrorMessage = "Количество подходов от 1 до 100.")]
    public int Sets { get; set; }

    [Range(1, 1000, ErrorMessage = "Количество повторений от 1 до 1000.")]
    public int Reps { get; set; }

    [Range(0, 1000, ErrorMessage = "Вес от 0 до 1000 кг.")]
    public decimal Weight { get; set; }
}