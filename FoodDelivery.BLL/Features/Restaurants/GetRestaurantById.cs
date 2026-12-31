using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using MediatR;

namespace FoodDelivery.BLL.Features.Restaurants;

public record GetRestaurantByIdQuery(int Id) : IRequest<RestaurantDto>;

public class GetRestaurantByIdHandler(AppDbContext db) : IRequestHandler<GetRestaurantByIdQuery, RestaurantDto>
{
    public async Task<RestaurantDto> Handle(GetRestaurantByIdQuery request, CancellationToken ct)
    {
        var restaurant = await db.Restaurants.FindAsync([request.Id], ct)
            ?? throw new NotFoundException("Ресторан", request.Id);

        return restaurant.ToDto();
    }
}
