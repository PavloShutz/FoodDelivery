using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Dishes;

public record UpdateDishCommand(int Id, SaveDishDto Dto) : IRequest;

public class UpdateDishHandler(AppDbContext db) : IRequestHandler<UpdateDishCommand>
{
    public async Task Handle(UpdateDishCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        var dish = await db.Dishes.FindAsync([request.Id], ct)
            ?? throw new NotFoundException("Страва", request.Id);

        if (!await db.Restaurants.AnyAsync(r => r.Id == dto.RestaurantId, ct))
        {
            throw new NotFoundException("Ресторан", dto.RestaurantId);
        }

        if (await db.Dishes.AnyAsync(d => d.RestaurantId == dto.RestaurantId && d.Name == dto.Name && d.Id != request.Id, ct))
        {
            throw new ConflictException($"У цьому ресторані вже є страва з назвою \"{dto.Name}\"");
        }

        dish.RestaurantId = dto.RestaurantId;
        dish.Name = dto.Name;
        dish.Description = dto.Description;
        dish.Price = dto.Price;
        dish.WeightGrams = dto.WeightGrams;
        dish.IsAvailable = dto.IsAvailable;
        await db.SaveChangesAsync(ct);
    }
}
