using System.ComponentModel.DataAnnotations;
using FoodDelivery.BLL.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Errors;

public class AppExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<AppExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (status, title) = exception switch
        {
            ValidationException => (StatusCodes.Status400BadRequest, "Некоректні дані"),
            NotFoundException => (StatusCodes.Status404NotFound, "Запис не знайдено"),
            ForbiddenException => (StatusCodes.Status403Forbidden, "Доступ заборонено"),
            ConflictException => (StatusCodes.Status409Conflict, "Конфлікт зі станом даних"),
            BusinessRuleException => (StatusCodes.Status422UnprocessableEntity, "Порушено правило предметної області"),
            _ => (StatusCodes.Status500InternalServerError, "Внутрішня помилка сервера"),
        };

        if (status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Необроблений виняток під час {Method} {Path}",
                httpContext.Request.Method, httpContext.Request.Path);
        }
        else
        {
            logger.LogWarning("{Status}: {Message}", status, exception.Message);
        }

        httpContext.Response.StatusCode = status;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                // Повідомлення непередбаченого винятку клієнту не показуємо
                Detail = status == StatusCodes.Status500InternalServerError ? null : exception.Message,
            },
        });
    }
}
