using FitnessDiaryAPI.DTO;
using FitnessDiaryAPI.Repositories;
using FitnessDiaryAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessDiaryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkoutsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<WorkoutsController> _logger;

    public WorkoutsController(IUnitOfWork uow, ILogger<WorkoutsController> logger)
    {
        _unitOfWork = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<WorkoutDTO>>> GetAll()
    {
        var workouts = await _unitOfWork.Workouts.GetAllAsync();

        _logger.LogInformation("Запрошен список тренировок, найдено {Count} записей", workouts.Count());

        return Ok(workouts.Select(w => w.ToDTO()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<WorkoutDTO>> GetById(int id)
    {
        var workout = await _unitOfWork.Workouts.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Тренировка с ID {id} не найдена.");

        return Ok(workout.ToDTO());
    }

    [HttpPost]
    public async Task<ActionResult<WorkoutDTO>> Create(CreateWorkoutDTO dto)
    {
        var workout = dto.ToModel();

        await _unitOfWork.Workouts.AddAsync(workout);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Создана тренировка с ID {Id}", workout.Id);

        return CreatedAtAction(nameof(GetById), new { id = workout.Id }, workout.ToDTO());
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<WorkoutDTO>> Update(int id, CreateWorkoutDTO dto)
    {
        var workout = await _unitOfWork.Workouts.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Тренировка с ID {id} не найдена.");

        workout.UpdateFrom(dto);

        await _unitOfWork.Workouts.UpdateAsync(workout);
        await _unitOfWork.SaveChangesAsync();

        return Ok(workout.ToDTO());
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var workout = await _unitOfWork.Workouts.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Тренировка с ID {id} не найдена.");

        await _unitOfWork.Workouts.RemoveAsync(workout);
        await _unitOfWork.SaveChangesAsync();

        return NoContent();
    }
}