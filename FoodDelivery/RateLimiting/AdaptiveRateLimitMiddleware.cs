using System.Diagnostics;

namespace FoodDelivery.Api.RateLimiting;

public sealed class AdaptiveRateLimitMiddleware(
    RequestDelegate next,
    AdaptiveRateLimitService rateLimitService)
{
    public async Task InvokeAsync(HttpContext context)
    {
        // Застосовуємо лише до API-ендпоїнтів (щоб не блокувати статику/Swagger)
        if (!context.Request.Path.StartsWithSegments("/api"))
        {
            await next(context);
            return;
        }

        if (!rateLimitService.TryAcquire())
        {
            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            context.Response.Headers.RetryAfter = "1";
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Too Many Requests",
                currentLimit = rateLimitService.CurrentLimit
            });
            return;
        }

        long start = Stopwatch.GetTimestamp();
        try
        {
            await next(context);
        }
        finally
        {
            rateLimitService.RecordLatency(Stopwatch.GetTimestamp() - start);
        }
    }
}