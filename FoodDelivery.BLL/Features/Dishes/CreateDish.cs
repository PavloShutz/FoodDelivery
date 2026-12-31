using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Dishes;

public record CreateDishCommand(SaveDishDto Dto) : IRequest<DishDto>;

public class CreateDishHandler(AppDbContext db) : IRequestHandler<CreateDishCommand, DishDto>
{
    public async Task<DishDto> Handle(CreateDishCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (!await db.Restaurants.AnyAsync(r => r.Id == dto.RestaurantId, ct))
        {
            throw new NotFoundException("Ресторан", dto.RestaurantId);
        }

        if (await db.Dishes.AnyAsync(d => d.RestaurantId == dto.RestaurantId && d.Name == dto.Name, ct))
        {
            throw new ConflictException($"У цьому ресторані вже є страва з назвою \"{dto.Name}\"");
        }

        var dish = new Dish
        {
            RestaurantId = dto.RestaurantId,
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            WeightGrams = dto.WeightGrams,
            IsAvailable = dto.IsAvailable,
        };
        db.Dishes.Add(dish);
        await db.SaveChangesAsync(ct);

        return dish.ToDto();
    }
}
