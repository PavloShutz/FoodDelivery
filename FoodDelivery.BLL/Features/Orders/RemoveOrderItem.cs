using FoodDelivery.BLL.Common;
using FoodDelivery.DAL.Data;
using MediatR;

namespace FoodDelivery.BLL.Features.Orders;

public record RemoveOrderItemCommand(int OrderId, int LineId) : IRequest;

public class RemoveOrderItemHandler(AppDbContext db, ICurrentUser user)
    : IRequestHandler<RemoveOrderItemCommand>
{
    public async Task Handle(RemoveOrderItemCommand request, CancellationToken ct)
    {
        var order = await OrderAccess.FindOrderAsync(db, user, request.OrderId, ct);
        OrderAccess.EnsureItemsEditable(order);
        var item = await OrderAccess.FindItemAsync(db, order.Id, request.LineId, ct);

        db.OrderItems.Remove(item);
        await db.SaveChangesAsync(ct);
    }
}
