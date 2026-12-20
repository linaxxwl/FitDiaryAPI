using FitnessDiaryAPI.DTO;
using FitnessDiaryAPI.Repositories;
using FitnessDiaryAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessDiaryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MuscleGroupsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<MuscleGroupsController> _logger;

    // IUnitOfWork и ILogger<T> через конструктор (Dependency Injection)
    public MuscleGroupsController(IUnitOfWork uow, ILogger<MuscleGroupsController> logger)
    {
        _unitOfWork = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MuscleGroupDTO>>> GetAll()
    {
        var groups = await _unitOfWork.MuscleGroups.GetAllAsync();

        // параметры передаются отдельно, а не склеиваются строкой
        _logger.LogInformation("Запрошен список групп мышц, найдено {Count} записей", groups.Count());

        return Ok(groups.Select(m => m.ToDTO()));
    }


    [HttpGet("{id:int}")]
    public async Task<ActionResult<MuscleGroupDTO>> GetById(int id)
    {
        var group = await _unitOfWork.MuscleGroups.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Группа мышц с ID {id} не найдена.");

        return Ok(group.ToDTO());
    }

    [HttpPost]
    public async Task<ActionResult<MuscleGroupDTO>> Create(CreateMuscleGroupDTO dto)
    {
        var group = dto.ToModel();

        await _unitOfWork.MuscleGroups.AddAsync(group);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Создана группа мышц с ID {Id}", group.Id);

        return CreatedAtAction(nameof(GetById), new { id = group.Id }, group.ToDTO());
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MuscleGroupDTO>> Update(int id, CreateMuscleGroupDTO dto)
    {
        var group = await _unitOfWork.MuscleGroups.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Группа мышц с ID {id} не найдена.");

        group.UpdateFrom(dto);

        await _unitOfWork.MuscleGroups.UpdateAsync(group);
        await _unitOfWork.SaveChangesAsync();

        return Ok(group.ToDTO());
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var group = await _unitOfWork.MuscleGroups.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Группа мышц с ID {id} не найдена.");

        await _unitOfWork.MuscleGroups.RemoveAsync(group);
        await _unitOfWork.SaveChangesAsync();

        return NoContent();
    }
}