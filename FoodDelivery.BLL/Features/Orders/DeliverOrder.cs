using FoodDelivery.BLL.Common;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;

namespace FoodDelivery.BLL.Features.Orders;

public record DeliverOrderCommand(int Id) : IRequest;

public class DeliverOrderHandler(AppDbContext db, ICurrentUser user)
    : IRequestHandler<DeliverOrderCommand>
{
    public async Task Handle(DeliverOrderCommand request, CancellationToken ct)
    {
        var order = await OrderAccess.FindOrderAsync(db, user, request.Id, ct);
        OrderAccess.EnsureCanChangeStatus(order, [OrderStatus.OnTheWay], OrderStatus.Delivered);

        order.Status = OrderStatus.Delivered;
        await db.SaveChangesAsync(ct);
    }
}
