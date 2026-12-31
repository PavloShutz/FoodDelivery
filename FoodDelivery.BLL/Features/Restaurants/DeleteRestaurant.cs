using FoodDelivery.BLL.Common;
using FoodDelivery.DAL.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Restaurants;

public record DeleteRestaurantCommand(int Id) : IRequest;

public class DeleteRestaurantHandler(AppDbContext db) : IRequestHandler<DeleteRestaurantCommand>
{
    public async Task Handle(DeleteRestaurantCommand request, CancellationToken ct)
    {
        var restaurant = await db.Restaurants.FindAsync([request.Id], ct)
            ?? throw new NotFoundException("Ресторан", request.Id);

        if (await db.Dishes.AnyAsync(d => d.RestaurantId == request.Id, ct))
        {
            throw new ConflictException("Неможливо видалити ресторан, у якого є страви");
        }

        db.Restaurants.Remove(restaurant);
        await db.SaveChangesAsync(ct);
    }
}
