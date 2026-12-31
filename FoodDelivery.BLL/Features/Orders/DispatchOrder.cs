using FoodDelivery.BLL.Common;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;

namespace FoodDelivery.BLL.Features.Orders;

public record DispatchOrderCommand(int Id) : IRequest;

public class DispatchOrderHandler(AppDbContext db, ICurrentUser user)
    : IRequestHandler<DispatchOrderCommand>
{
    public async Task Handle(DispatchOrderCommand request, CancellationToken ct)
    {
        var order = await OrderAccess.FindOrderAsync(db, user, request.Id, ct);
        OrderAccess.EnsureCanChangeStatus(order, [OrderStatus.Cooking], OrderStatus.OnTheWay);

        order.Status = OrderStatus.OnTheWay;
        await db.SaveChangesAsync(ct);
    }
}
