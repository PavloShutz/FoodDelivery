using FoodDelivery.Api.Auth;
using FoodDelivery.Api.Dtos;
using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    AppDbContext db,
    IPasswordHasher<User> hasher,
    TokenService tokens) : ControllerBase
{
    // POST /api/auth/register
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MeDto>> Register(RegisterDto dto, CancellationToken ct)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(u => u.Email == email, ct))
        {
            throw new ConflictException($"Користувач з email {email} уже існує");
        }

        // Роль не приймається з запиту: інакше будь-хто зареєструється адміністратором
        var role = await db.Roles.FirstAsync(r => r.Name == RoleNames.Customer, ct);
        var user = new User { Email = email, RoleId = role.Id, CreatedAt = DateTime.UtcNow };
        user.PasswordHash = hasher.HashPassword(user, dto.Password);

        var customer = new Customer
        {
            FullName = dto.FullName.Trim(),
            Phone = dto.Phone.Trim(),
            DefaultAddress = dto.DefaultAddress.Trim(),
            User = user,
        };
        db.Customers.Add(customer); // user додається разом з профілем
        await db.SaveChangesAsync(ct);

        return Created("/api/me", new MeDto(user.Id, user.Email, role.Name, customer.Id, customer.FullName));
    }

    // POST /api/auth/login
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TokenDto>> Login(LoginDto dto, CancellationToken ct)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await db.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == email, ct);

        // Одне повідомлення на всі причини: не підказуємо, який email зареєстровано
        if (user is null
            || !user.IsActive
            || hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password) == PasswordVerificationResult.Failed)
        {
            return Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Не вдалося увійти",
                detail: "Неправильний email або пароль");
        }

        return tokens.CreateToken(user);
    }
}
