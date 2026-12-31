using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Restaurants;

public record CreateRestaurantCommand(SaveRestaurantDto Dto) : IRequest<RestaurantDto>;

public class CreateRestaurantHandler(AppDbContext db) : IRequestHandler<CreateRestaurantCommand, RestaurantDto>
{
    public async Task<RestaurantDto> Handle(CreateRestaurantCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (await db.Restaurants.AnyAsync(r => r.Name == dto.Name, ct))
        {
            throw new ConflictException($"Ресторан із назвою \"{dto.Name}\" уже існує");
        }

        var restaurant = new Restaurant
        {
            Name = dto.Name,
            Address = dto.Address,
            MinOrderAmount = dto.MinOrderAmount,
            IsOpen = dto.IsOpen,
        };
        db.Restaurants.Add(restaurant);
        await db.SaveChangesAsync(ct);

        return restaurant.ToDto();
    }
}
