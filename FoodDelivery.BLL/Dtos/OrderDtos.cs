using System.ComponentModel.DataAnnotations;
using FoodDelivery.BLL.Common;
using FoodDelivery.DAL.Entities;

namespace FoodDelivery.BLL.Dtos;

public record OrderListItemDto(
    int Id,
    string CustomerName,
    string? RestaurantName,
    DateTime CreatedAt,
    OrderStatus Status,
    decimal TotalAmount);

public record OrderItemDto(
    int Id,
    int DishId,
    string DishName,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal);

public record OrderDetailsDto(
    int Id,
    int CustomerId,
    string CustomerName,
    string? RestaurantName,
    string DeliveryAddress,
    DateTime CreatedAt,
    OrderStatus Status,
    List<OrderItemDto> Items,
    decimal TotalAmount);

public class OrderQuery : PageQuery
{
    public OrderStatus? Status { get; set; }
    public int? RestaurantId { get; set; }
    public bool Desc { get; set; } = true;
}

public record CreateOrderDto(
    [Range(1, int.MaxValue)] int? CustomerId = null,
    [StringLength(200, MinimumLength = 5)] string? DeliveryAddress = null) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DeliveryAddress is not null && DeliveryAddress.Trim().Length < 5)
        {
            yield return new ValidationResult(
                "Адреса доставки має містити щонайменше 5 символів",
                [nameof(DeliveryAddress)]);
        }
    }
}

public record AddOrderItemDto(
    [Range(1, int.MaxValue)] int DishId,
    [Range(1, 20)] int Quantity);

public record UpdateOrderItemDto(
    [Range(1, 20)] int Quantity);
