namespace FitnessDiaryAPI.Models;

/// <summary>
/// упражнение внутри тренировки. связующая сущность для связи многие ко многим
/// между Workout и Exercise. хранит свои данные: подходы, повторения, вес
/// </summary>
public class WorkoutExercise
{
    public int Id { get; set; }

    public int WorkoutId { get; set; }
    public Workout? Workout { get; set; }

    public int ExerciseId { get; set; }
    public Exercise? Exercise { get; set; }

    public int Sets { get; set; }      // количество подходов
    public int Reps { get; set; }      // повторений в подходе
    public decimal Weight { get; set; } // рабочий вес, кг
}