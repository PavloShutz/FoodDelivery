using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Restaurants;

public record GetRestaurantsQuery : IRequest<List<RestaurantDto>>;

public class GetRestaurantsHandler(AppDbContext db) : IRequestHandler<GetRestaurantsQuery, List<RestaurantDto>>
{
    public async Task<List<RestaurantDto>> Handle(GetRestaurantsQuery request, CancellationToken ct)
    {
        return await db.Restaurants
            .OrderBy(r => r.MinOrderAmount)
            .Select(r => new RestaurantDto(r.Id, r.Name, r.Address, r.MinOrderAmount, r.IsOpen))
            .ToListAsync(ct);
    }
}
