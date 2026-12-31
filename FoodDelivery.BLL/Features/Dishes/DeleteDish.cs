using FoodDelivery.BLL.Common;
using FoodDelivery.DAL.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Dishes;

public record DeleteDishCommand(int Id) : IRequest;

public class DeleteDishHandler(AppDbContext db) : IRequestHandler<DeleteDishCommand>
{
    public async Task Handle(DeleteDishCommand request, CancellationToken ct)
    {
        var dish = await db.Dishes.FindAsync([request.Id], ct)
            ?? throw new NotFoundException("Страва", request.Id);

        if (await db.OrderItems.AnyAsync(i => i.DishId == request.Id, ct))
        {
            throw new ConflictException("Неможливо видалити страву, яка є в замовленнях");
        }

        db.Dishes.Remove(dish);
        await db.SaveChangesAsync(ct);
    }
}
