using FitnessDiaryAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessDiaryAPI.Controllers;

/// <summary>
/// контроллер чтобы проверить что API работает с бд
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MuscleGroupsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ILogger<MuscleGroupsController> _logger;

    // AppDbContext и ILogger<T>  через конструктор (Dependency Injection)
    public MuscleGroupsController(AppDbContext db, ILogger<MuscleGroupsController> logger)
    {
        _db = db;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult> GetAll()
    {
        var groups = await _db.MuscleGroups
            .Select(m => new { m.Id, m.Name, ExercisesCount = m.Exercises.Count })
            .ToListAsync();

        // параметры передаются отдельно, а не склеиваются строкой
        _logger.LogInformation("Запрошен список групп мышц, найдено {Count} записей", groups.Count);

        return Ok(groups);
    }
}