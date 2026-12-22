using Microsoft.AspNetCore.Diagnostics;
using MiniProject.Domain;

namespace MiniProject.Api.Endpoints;

/// <summary>Перетворює винятки на HTTP-відповіді у форматі ProblemDetails.</summary>
public class ApiExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, detail) = exception switch
        {
            DomainValidationException => (StatusCodes.Status400BadRequest, exception.Message),
            DomainConflictException => (StatusCodes.Status409Conflict, exception.Message),
            BadHttpRequestException bad => (bad.StatusCode, "Не вдалося прочитати запит: перевірте JSON і типи полів."),
            _ => (0, "")
        };

        if (status == 0)
            return false; // невідома помилка: стандартна відповідь 500

        await Results.Problem(detail, statusCode: status).ExecuteAsync(context);
        return true;
    }
}
