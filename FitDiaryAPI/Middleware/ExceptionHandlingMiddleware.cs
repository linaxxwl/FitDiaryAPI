using System.Diagnostics;
using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace FitnessDiaryAPI.Middleware;

public class ExceptionHandlingMiddleware
{
    // делегат для работы конвейера запросов
    private readonly RequestDelegate _next;
    // подключенное логирование
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // вызов следующего middleware заключен в блок try
            await _next(context);
        }
        catch (Exception ex)
        {
            // при исключении событие пишется в лог и обрабатывается отдельным методом
            _logger.LogError(ex, "Произошло необработанное исключение: {Message}", ex.Message);
            await HandleException(context, ex);
        }
    }

    private static async Task HandleException(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        // по умолчанию считаем, что произошла ошибка сервера
        HttpStatusCode statusCode = HttpStatusCode.InternalServerError; // 500
        string title = "Internal Server Error";
        string detail = "Произошла внутренняя ошибка сервера.";

        // проверяем тип исключения и задаем параметры ответа
        switch (exception)
        {
            case KeyNotFoundException:
                statusCode = HttpStatusCode.NotFound;
                title = "Not Found";
                detail = exception.Message;
                break;

            case DbUpdateException:
                statusCode = HttpStatusCode.Conflict;
                title = "Conflict";
                detail = "Операцию нельзя выполнить: нарушена целостность данных " +
                         "(связанная запись не существует, дублируется или используется в других записях).";
                break;

            case Npgsql.NpgsqlException:
                detail = "Ошибка при подключении к базе данных";
                break;

            case ArgumentException:
            case InvalidOperationException:
                statusCode = HttpStatusCode.BadRequest;
                title = "Bad Request";
                detail = exception.Message;
                break;

            case UnauthorizedAccessException:
                statusCode = HttpStatusCode.Unauthorized;
                title = "Unauthorized";
                detail = "Доступ запрещен";
                break;
        }

        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            title,
            status = (int)statusCode,
            detail,
            instance = context.Request.Path.Value,
            traceId = Activity.Current?.Id ?? context.TraceIdentifier
        };

        // собираем ответ в json
        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });

        await context.Response.WriteAsync(json);
    }
}