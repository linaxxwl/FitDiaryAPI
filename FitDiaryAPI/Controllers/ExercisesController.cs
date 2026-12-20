using FitnessDiaryAPI.DTO;
using FitnessDiaryAPI.Repositories;
using FitnessDiaryAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessDiaryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExercisesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ExercisesController> _logger;

    public ExercisesController(IUnitOfWork uow, ILogger<ExercisesController> logger)
    {
        _unitOfWork = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExerciseDTO>>> GetAll()
    {
        var exercises = await _unitOfWork.Exercises.GetAllAsync();

        _logger.LogInformation("Запрошен список упражнений, найдено {Count} записей", exercises.Count());

        return Ok(exercises.Select(e => e.ToDTO()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExerciseDTO>> GetById(int id)
    {
        var exercise = await _unitOfWork.Exercises.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Упражнение с ID {id} не найдено.");

        return Ok(exercise.ToDTO());
    }

    [HttpPost]
    public async Task<ActionResult<ExerciseDTO>> Create(CreateExerciseDTO dto)
    {
        var exercise = dto.ToModel();

        await _unitOfWork.Exercises.AddAsync(exercise);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Создано упражнение с ID {Id}", exercise.Id);

        return CreatedAtAction(nameof(GetById), new { id = exercise.Id }, exercise.ToDTO());
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ExerciseDTO>> Update(int id, CreateExerciseDTO dto)
    {
        var exercise = await _unitOfWork.Exercises.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Упражнение с ID {id} не найдено.");

        exercise.UpdateFrom(dto);

        await _unitOfWork.Exercises.UpdateAsync(exercise);
        await _unitOfWork.SaveChangesAsync();

        return Ok(exercise.ToDTO());
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var exercise = await _unitOfWork.Exercises.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Упражнение с ID {id} не найдено.");

        await _unitOfWork.Exercises.RemoveAsync(exercise);
        await _unitOfWork.SaveChangesAsync();

        return NoContent();
    }
}