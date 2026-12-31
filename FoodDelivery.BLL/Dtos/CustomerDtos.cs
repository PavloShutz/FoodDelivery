namespace FoodDelivery.BLL.Dtos;

public record CustomerListItemDto(
    int Id,
    string FullName,
    string Phone,
    string DefaultAddress,
    string? Email,
    int OrdersCount);
