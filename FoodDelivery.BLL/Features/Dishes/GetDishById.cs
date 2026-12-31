using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Dishes;

public record GetDishByIdQuery(int Id) : IRequest<DishDetailsDto>;

public class GetDishByIdHandler(AppDbContext db) : IRequestHandler<GetDishByIdQuery, DishDetailsDto>
{
    public async Task<DishDetailsDto> Handle(GetDishByIdQuery request, CancellationToken ct)
    {
        var dish = await db.Dishes
            .Where(d => d.Id == request.Id)
            .Select(d => new DishDetailsDto(
                d.Id, d.Name, d.Description, d.Price, d.WeightGrams, d.IsAvailable,
                d.RestaurantId, d.Restaurant.Name))
            .FirstOrDefaultAsync(ct);

        return dish ?? throw new NotFoundException("Страва", request.Id);
    }
}
