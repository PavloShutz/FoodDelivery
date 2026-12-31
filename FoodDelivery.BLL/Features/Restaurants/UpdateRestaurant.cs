using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Restaurants;

public record UpdateRestaurantCommand(int Id, SaveRestaurantDto Dto) : IRequest;

public class UpdateRestaurantHandler(AppDbContext db) : IRequestHandler<UpdateRestaurantCommand>
{
    public async Task Handle(UpdateRestaurantCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        var restaurant = await db.Restaurants.FindAsync([request.Id], ct)
            ?? throw new NotFoundException("Ресторан", request.Id);

        if (await db.Restaurants.AnyAsync(r => r.Name == dto.Name && r.Id != request.Id, ct))
        {
            throw new ConflictException($"Ресторан із назвою \"{dto.Name}\" уже існує");
        }

        restaurant.Name = dto.Name;
        restaurant.Address = dto.Address;
        restaurant.MinOrderAmount = dto.MinOrderAmount;
        restaurant.IsOpen = dto.IsOpen;
        await db.SaveChangesAsync(ct);
    }
}
