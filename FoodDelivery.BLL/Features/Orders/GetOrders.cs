using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using MediatR;

namespace FoodDelivery.BLL.Features.Orders;

public record GetOrdersQuery(OrderQuery Query, bool OnlyMine = false) : IRequest<PagedResult<OrderListItemDto>>;

public class GetOrdersHandler(AppDbContext db, ICurrentUser user)
    : IRequestHandler<GetOrdersQuery, PagedResult<OrderListItemDto>>
{
    public async Task<PagedResult<OrderListItemDto>> Handle(GetOrdersQuery request, CancellationToken ct)
    {
        var query = request.Query;

        if (request.OnlyMine)
        {
            var myCustomerId = await OrderAccess.FindCurrentCustomerIdAsync(db, user, ct);
            return myCustomerId is null
                ? new PagedResult<OrderListItemDto>([], query.Page, query.PageSize, 0)
                : await OrderAccess.QueryOrdersAsync(db, query, myCustomerId, ct);
        }

        // Customer бачить лише свої замовлення, Staff і Admin — усі
        var ownCustomerId = await OrderAccess.GetOwnCustomerIdAsync(db, user, ct);
        return await OrderAccess.QueryOrdersAsync(db, query, ownCustomerId, ct);
    }
}
