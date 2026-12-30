using System.Text.Json.Serialization;
using FoodDelivery.Api.DIs;
using FoodDelivery.Api.Errors;
using FoodDelivery.Api.RateLimiting;
using FoodDelivery.DAL.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace FoodDelivery.Api;

public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllers()
            .AddJsonOptions(options =>
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        builder.Services.AddOpenApi();
        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<AppExceptionHandler>();
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(builder.Configuration.GetConnectionString("Default")));
        builder.Services.AddScoped<IDishNameChecker, DishNameChecker>();
        builder.Services.Configure<AdaptiveRateLimitOptions>(options =>
        {
            options.WindowSize = 10;
            options.BaseLimit = 50;
            options.MinLimit = 20;
            options.MaxLimit = 150;
            options.Alpha = 0.7;
            options.MaxAllowedSlope = 25.0;
            options.TargetLatencyMs = 150;
        });

        builder.Services.AddSingleton<AdaptiveRateLimitService>();
        builder.Services.AddHostedService<AdaptiveRateLimitUpdater>();

        var app = builder.Build();

        // Підключення middleware (до MapControllers / MapEndpoints)
        app.UseMiddleware<AdaptiveRateLimitMiddleware>();

        app.UseExceptionHandler();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseHttpsRedirection();
        app.MapControllers();

        app.Run();
    }
}
