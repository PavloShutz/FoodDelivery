using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Me;

public record GetMeQuery : IRequest<MeDto>;

public class GetMeHandler(AppDbContext db, ICurrentUser currentUser)
    : IRequestHandler<GetMeQuery, MeDto>
{
    public async Task<MeDto> Handle(GetMeQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId;

        // Користувача могли видалити, поки токен ще діє
        var user = await db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw new NotFoundException("Користувач", userId);
        var customer = await db.Customers.FirstOrDefaultAsync(c => c.UserId == userId, ct);

        return new MeDto(user.Id, user.Email, user.Role.Name, customer?.Id, customer?.FullName);
    }
}
