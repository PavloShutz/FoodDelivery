using FoodDelivery.BLL.Common;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;

namespace FoodDelivery.BLL.Features.Orders;

public record CancelOrderCommand(int Id) : IRequest;

public class CancelOrderHandler(AppDbContext db, ICurrentUser user)
    : IRequestHandler<CancelOrderCommand>
{
    public async Task Handle(CancelOrderCommand request, CancellationToken ct)
    {
        var order = await OrderAccess.FindOrderAsync(db, user, request.Id, ct);

        // Правило: скасування можливе лише в статусі New (409 Conflict)
        OrderAccess.EnsureCanChangeStatus(order, [OrderStatus.New], OrderStatus.Cancelled);

        order.Status = OrderStatus.Cancelled;
        await db.SaveChangesAsync(ct);
    }
}
