using System.ComponentModel.DataAnnotations;
using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;

namespace FoodDelivery.BLL.Features.Orders;

public record CreateOrderCommand(CreateOrderDto Dto) : IRequest<OrderDetailsDto>;

public class CreateOrderHandler(AppDbContext db, ICurrentUser user, TimeProvider time)
    : IRequestHandler<CreateOrderCommand, OrderDetailsDto>
{
    public async Task<OrderDetailsDto> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        var dto = request.Dto;

        // Для Customer — профіль з токена, для Staff і Admin — з тіла запиту
        var customerId = await OrderAccess.GetOwnCustomerIdAsync(db, user, ct)
            ?? dto.CustomerId
            ?? throw new ValidationException("Вкажіть клієнта (customerId)");

        var customer = await db.Customers.FindAsync([customerId], ct)
            ?? throw new NotFoundException("Клієнт", customerId);

        var order = new Order
        {
            CustomerId = customer.Id,
            DeliveryAddress = dto.DeliveryAddress?.Trim() ?? customer.DefaultAddress,
            CreatedAt = time.GetUtcNow().UtcDateTime,
            Status = OrderStatus.New,
        };

        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);

        return (await OrderAccess.LoadDetailsAsync(db, order.Id, ct))!;
    }
}
