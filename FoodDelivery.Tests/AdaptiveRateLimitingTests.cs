using FoodDelivery.Api.RateLimiting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace FoodDelivery.Tests;

public class AdaptiveRateLimitingTests
{
    [Fact]
    public void TryAcquire_AllowsUpToCurrentLimitAndRejectsExcess()
    {
        var options = Options.Create(new AdaptiveRateLimitOptions
        {
            BaseLimit = 3,
            MinLimit = 1,
            MaxLimit = 10,
            WindowSize = 5
        });
        var service = new AdaptiveRateLimitService(options);

        Assert.True(service.TryAcquire());
        Assert.True(service.TryAcquire());
        Assert.True(service.TryAcquire());
        Assert.False(service.TryAcquire());

        var snapshot = service.RecalculateAndReset();

        Assert.Equal(4, snapshot.ActualRps);
        Assert.Equal(3, snapshot.Http200Count);
        Assert.Equal(1, snapshot.Http429Count);
    }

    [Fact]
    public async Task Middleware_NonApiPath_BypassesRateLimiter()
    {
        var options = Options.Create(new AdaptiveRateLimitOptions
        {
            BaseLimit = 0,
            MinLimit = 0,
            MaxLimit = 10
        });
        var service = new AdaptiveRateLimitService(options);
        var nextCalled = false;

        var middleware = new AdaptiveRateLimitMiddleware(
            _ =>
            {
                nextCalled = true;
                return Task.CompletedTask;
            },
            service);

        var context = new DefaultHttpContext();
        context.Request.Path = "/scalar/v1";

        await middleware.InvokeAsync(context);

        Assert.True(nextCalled);
        Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
    }

    [Fact]
    public async Task Middleware_ApiPathWhenLimitExceeded_Returns429WithRetryAfter()
    {
        var options = Options.Create(new AdaptiveRateLimitOptions
        {
            BaseLimit = 1,
            MinLimit = 1,
            MaxLimit = 10
        });
        var service = new AdaptiveRateLimitService(options);
        Assert.True(service.TryAcquire());

        var nextCalled = false;
        var middleware = new AdaptiveRateLimitMiddleware(
            _ =>
            {
                nextCalled = true;
                return Task.CompletedTask;
            },
            service);

        var context = new DefaultHttpContext();
        context.Request.Path = "/api/dishes";
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context);

        Assert.False(nextCalled);
        Assert.Equal(StatusCodes.Status429TooManyRequests, context.Response.StatusCode);
        Assert.Equal("1", context.Response.Headers.RetryAfter.ToString());
    }
}
