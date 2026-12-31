using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Orders;

public record AddOrderItemCommand(int OrderId, AddOrderItemDto Dto) : IRequest<OrderItemDto>;

public class AddOrderItemHandler(AppDbContext db, ICurrentUser user)
    : IRequestHandler<AddOrderItemCommand, OrderItemDto>
{
    public async Task<OrderItemDto> Handle(AddOrderItemCommand request, CancellationToken ct)
    {
        var dto = request.Dto;

        var order = await OrderAccess.FindOrderAsync(db, user, request.OrderId, ct);
        OrderAccess.EnsureItemsEditable(order);

        var dish = await db.Dishes
            .Include(d => d.Restaurant)
            .FirstOrDefaultAsync(d => d.Id == dto.DishId, ct)
            ?? throw new NotFoundException("Страва", dto.DishId);

        if (await db.OrderItems.AnyAsync(i => i.OrderId == order.Id && i.DishId == dish.Id, ct))
        {
            throw new ConflictException($"Страва \"{dish.Name}\" уже додана до замовлення");
        }

        // Правило: страва має бути доступною, а її ресторан — відкритим
        if (!dish.IsAvailable)
        {
            throw new BusinessRuleException($"Страва \"{dish.Name}\" зараз недоступна");
        }

        if (!dish.Restaurant.IsOpen)
        {
            throw new BusinessRuleException($"Ресторан \"{dish.Restaurant.Name}\" зараз зачинений");
        }

        // Правило: усі страви замовлення мають бути з одного ресторану
        var existingRestaurant = await db.OrderItems
            .Where(i => i.OrderId == order.Id)
            .OrderBy(i => i.Id)
            .Select(i => new { i.Dish.RestaurantId, RestaurantName = i.Dish.Restaurant.Name })
            .FirstOrDefaultAsync(ct);

        if (existingRestaurant is not null && existingRestaurant.RestaurantId != dish.RestaurantId)
        {
            throw new BusinessRuleException(
                $"У замовленні вже є страви з ресторану \"{existingRestaurant.RestaurantName}\", не можна додати страву з ресторану \"{dish.Restaurant.Name}\"");
        }

        var item = new OrderItem
        {
            OrderId = order.Id,
            DishId = dish.Id,
            Quantity = dto.Quantity,
            UnitPrice = dish.Price,
        };

        db.OrderItems.Add(item);
        await db.SaveChangesAsync(ct);

        return new OrderItemDto(item.Id, dish.Id, dish.Name, item.Quantity, item.UnitPrice, item.Quantity * item.UnitPrice);
    }
}
