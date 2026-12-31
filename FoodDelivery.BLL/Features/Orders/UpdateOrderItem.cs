using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using MediatR;

namespace FoodDelivery.BLL.Features.Orders;

public record UpdateOrderItemCommand(int OrderId, int LineId, UpdateOrderItemDto Dto) : IRequest;

public class UpdateOrderItemHandler(AppDbContext db, ICurrentUser user)
    : IRequestHandler<UpdateOrderItemCommand>
{
    public async Task Handle(UpdateOrderItemCommand request, CancellationToken ct)
    {
        var order = await OrderAccess.FindOrderAsync(db, user, request.OrderId, ct);
        OrderAccess.EnsureItemsEditable(order);
        var item = await OrderAccess.FindItemAsync(db, order.Id, request.LineId, ct);

        item.Quantity = request.Dto.Quantity;
        await db.SaveChangesAsync(ct);
    }
}
