using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using MediatR;

namespace FoodDelivery.BLL.Features.Customers;

public record GetCustomersQuery(PageQuery Query) : IRequest<PagedResult<CustomerListItemDto>>;

public class GetCustomersHandler(AppDbContext db)
    : IRequestHandler<GetCustomersQuery, PagedResult<CustomerListItemDto>>
{
    public async Task<PagedResult<CustomerListItemDto>> Handle(GetCustomersQuery request, CancellationToken ct)
    {
        return await db.Customers
            .OrderBy(c => c.FullName).ThenBy(c => c.Id)
            .Select(c => new CustomerListItemDto(
                c.Id,
                c.FullName,
                c.Phone,
                c.DefaultAddress,
                c.User != null ? c.User.Email : null,
                c.Orders.Count))
            .ToPagedResultAsync(request.Query, ct);
    }
}
