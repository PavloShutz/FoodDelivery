using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Orders;

public record GetCustomerOrdersQuery(int CustomerId, OrderQuery Query) : IRequest<PagedResult<OrderListItemDto>>;

public class GetCustomerOrdersHandler(AppDbContext db)
    : IRequestHandler<GetCustomerOrdersQuery, PagedResult<OrderListItemDto>>
{
    public async Task<PagedResult<OrderListItemDto>> Handle(GetCustomerOrdersQuery request, CancellationToken ct)
    {
        if (!await db.Customers.AnyAsync(c => c.Id == request.CustomerId, ct))
        {
            throw new NotFoundException("Клієнт", request.CustomerId);
        }

        return await OrderAccess.QueryOrdersAsync(db, request.Query, request.CustomerId, ct);
    }
}
