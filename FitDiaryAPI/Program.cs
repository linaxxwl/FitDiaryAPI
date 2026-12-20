using FitnessDiaryAPI.Data;
using FitnessDiaryAPI.Repositories;
using Microsoft.EntityFrameworkCore;

// создается объект строителя веб-приложения
var builder = WebApplication.CreateBuilder(args);

// настройка логирования (провайдеры и уровни берутся из секции Logging в appsettings.json)
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.AddConfiguration(builder.Configuration.GetSection("Logging"));

// регистрация служб для контроллеров и генерации Swagger-документации
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// строка подключения читается из конфигурации
var connectionString = builder.Configuration.GetConnectionString("PostgreConnection")
    ?? throw new InvalidOperationException("Не найдена строка подключения 'PostgreConnection'");

// регистрация контекста бд в контейнере служб 
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));


// регистрация репозиториев и unit of work
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// создается вебприложение на основе сконфигурированного строителя
var app = builder.Build();

// swagger подключается только в режиме разработки
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// автоматическое перенаправление http запросов на https
app.UseHttpsRedirection();

app.UseAuthorization();

// включение сопоставления URL с контроллерами
app.MapControllers();

app.Run();