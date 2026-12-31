namespace FoodDelivery.BLL.Dtos;

// CustomerId і FullName — null для оператора й адміністратора: профілю клієнта в них немає
public record MeDto(int UserId, string Email, string Role, int? CustomerId, string? FullName);
