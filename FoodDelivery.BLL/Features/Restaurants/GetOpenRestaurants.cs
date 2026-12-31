using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Restaurants;

public record GetOpenRestaurantsQuery : IRequest<List<RestaurantDto>>;

public class GetOpenRestaurantsHandler(AppDbContext db) : IRequestHandler<GetOpenRestaurantsQuery, List<RestaurantDto>>
{
    public async Task<List<RestaurantDto>> Handle(GetOpenRestaurantsQuery request, CancellationToken ct)
    {
        return await db.Restaurants
            .Where(r => r.IsOpen)
            .OrderBy(r => r.MinOrderAmount)
            .Select(r => new RestaurantDto(r.Id, r.Name, r.Address, r.MinOrderAmount, r.IsOpen))
            .ToListAsync(ct);
    }
}
