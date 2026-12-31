using System.Text;
using System.Text.Json.Serialization;
using FoodDelivery.Api.Auth;
using FoodDelivery.Api.DIs;
using FoodDelivery.Api.Errors;
using FoodDelivery.Api.RateLimiting;
using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Features.Dishes;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

namespace FoodDelivery.Api;

public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // ---- Параметри JWT ----
        var jwtSection = builder.Configuration.GetSection(JwtOptions.SectionName);
        var jwt = jwtSection.Get<JwtOptions>() ?? new JwtOptions();
        if (Encoding.UTF8.GetByteCount(jwt.Key) < 32)
        {
            throw new InvalidOperationException("Jwt:Key не задано або він коротший за 32 байти. Перевірте User Secrets.");
        }

        builder.Services.Configure<JwtOptions>(jwtSection);
        builder.Services.AddSingleton<TokenService>();
        builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();

        // ---- Автентифікація й авторизація ----
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false; // клейми лишаються з короткими назвами: sub, email, role
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    NameClaimType = AppClaims.Email,
                    RoleClaimType = AppClaims.Role,
                };
            });

        builder.Services.AddAuthorizationBuilder()
            .AddPolicy(Policies.AdminOnly, policy => policy.RequireRole(RoleNames.Admin))
            .AddPolicy(Policies.StaffOnly, policy => policy.RequireRole(RoleNames.Admin, RoleNames.Staff));

        // Add services to the container.
        builder.Services.AddControllers()
            .AddJsonOptions(options =>
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        builder.Services.AddOpenApi(options =>
            options.AddDocumentTransformer<BearerSecuritySchemeTransformer>());
        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<AppExceptionHandler>();
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(builder.Configuration.GetConnectionString("Default")));
        builder.Services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<GetDishesQuery>());
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<ICurrentUser, CurrentUser>();
        builder.Services.AddSingleton(TimeProvider.System);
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
        app.UseStatusCodePages();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference(options =>
                options.AddPreferredSecuritySchemes(["Bearer"]));
        }

        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}
