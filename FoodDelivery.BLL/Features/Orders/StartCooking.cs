using FoodDelivery.BLL.Common;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Orders;

public record StartCookingCommand(int Id) : IRequest;

public class StartCookingHandler(AppDbContext db, ICurrentUser user)
    : IRequestHandler<StartCookingCommand>
{
    public async Task Handle(StartCookingCommand request, CancellationToken ct)
    {
        var order = await OrderAccess.FindOrderAsync(db, user, request.Id, ct);
        OrderAccess.EnsureCanChangeStatus(order, [OrderStatus.New], OrderStatus.Cooking);

        // Правило: у Cooking переводиться лише непорожнє замовлення із сумою ≥ MinOrderAmount ресторану
        var restaurant = await db.OrderItems
            .Where(i => i.OrderId == order.Id)
            .OrderBy(i => i.Id)
            .Select(i => new { i.Dish.Restaurant.Name, i.Dish.Restaurant.MinOrderAmount })
            .FirstOrDefaultAsync(ct);

        if (restaurant is null)
        {
            throw new BusinessRuleException("Не можна почати приготування порожнього замовлення");
        }

        var totalAmount = await db.OrderItems
            .Where(i => i.OrderId == order.Id)
            .SumAsync(i => i.Quantity * i.UnitPrice, ct);

        if (totalAmount < restaurant.MinOrderAmount)
        {
            throw new BusinessRuleException(
                $"Сума замовлення ({totalAmount:0.##} грн) менша за мінімальну суму ресторану \"{restaurant.Name}\" ({restaurant.MinOrderAmount:0.##} грн)");
        }

        order.Status = OrderStatus.Cooking;
        await db.SaveChangesAsync(ct);
    }
}
