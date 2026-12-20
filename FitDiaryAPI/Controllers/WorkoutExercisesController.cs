using FitnessDiaryAPI.DTO;
using FitnessDiaryAPI.Repositories;
using FitnessDiaryAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessDiaryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkoutExercisesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<WorkoutExercisesController> _logger;

    public WorkoutExercisesController(IUnitOfWork uow, ILogger<WorkoutExercisesController> logger)
    {
        _unitOfWork = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<WorkoutExerciseDTO>>> GetAll()
    {
        var items = await _unitOfWork.WorkoutExercises.GetAllAsync();

        _logger.LogInformation("Запрошен список упражнений в тренировках, найдено {Count} записей", items.Count());

        return Ok(items.Select(we => we.ToDTO()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<WorkoutExerciseDTO>> GetById(int id)
    {
        var item = await _unitOfWork.WorkoutExercises.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Запись упражнения в тренировке с ID {id} не найдена.");

        return Ok(item.ToDTO());
    }

    [HttpPost]
    public async Task<ActionResult<WorkoutExerciseDTO>> Create(CreateWorkoutExerciseDTO dto)
    {
        var item = dto.ToModel();

        await _unitOfWork.WorkoutExercises.AddAsync(item);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Создана запись упражнения в тренировке с ID {Id}", item.Id);

        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item.ToDTO());
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<WorkoutExerciseDTO>> Update(int id, CreateWorkoutExerciseDTO dto)
    {
        var item = await _unitOfWork.WorkoutExercises.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Запись упражнения в тренировке с ID {id} не найдена.");

        item.UpdateFrom(dto);

        await _unitOfWork.WorkoutExercises.UpdateAsync(item);
        await _unitOfWork.SaveChangesAsync();

        return Ok(item.ToDTO());
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var item = await _unitOfWork.WorkoutExercises.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Запись упражнения в тренировке с ID {id} не найдена.");

        await _unitOfWork.WorkoutExercises.RemoveAsync(item);
        await _unitOfWork.SaveChangesAsync();

        return NoContent();
    }
}