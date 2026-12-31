using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Restaurants;

public record GetRestaurantDishesQuery(int RestaurantId) : IRequest<List<DishDto>>;

public class GetRestaurantDishesHandler(AppDbContext db) : IRequestHandler<GetRestaurantDishesQuery, List<DishDto>>
{
    public async Task<List<DishDto>> Handle(GetRestaurantDishesQuery request, CancellationToken ct)
    {
        if (!await db.Restaurants.AnyAsync(r => r.Id == request.RestaurantId, ct))
        {
            throw new NotFoundException("Ресторан", request.RestaurantId);
        }

        return await db.Dishes
            .Where(d => d.RestaurantId == request.RestaurantId)
            .OrderByDescending(d => d.Price)
            .Select(d => new DishDto(d.Id, d.RestaurantId, d.Name, d.Description, d.Price, d.WeightGrams, d.IsAvailable))
            .ToListAsync(ct);
    }
}
