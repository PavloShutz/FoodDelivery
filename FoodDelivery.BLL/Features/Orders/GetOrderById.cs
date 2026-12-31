using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using MediatR;

namespace FoodDelivery.BLL.Features.Orders;

public record GetOrderByIdQuery(int Id) : IRequest<OrderDetailsDto>;

public class GetOrderByIdHandler(AppDbContext db, ICurrentUser user)
    : IRequestHandler<GetOrderByIdQuery, OrderDetailsDto>
{
    public async Task<OrderDetailsDto> Handle(GetOrderByIdQuery request, CancellationToken ct)
    {
        var order = await OrderAccess.LoadDetailsAsync(db, request.Id, ct)
            ?? throw new NotFoundException("Замовлення", request.Id);
        await OrderAccess.EnsureOwnerAsync(db, user, order.CustomerId, ct);
        return order;
    }
}
