using System.ComponentModel.DataAnnotations;
using FoodDelivery.DAL.Entities;

namespace FoodDelivery.Api.Dtos;

public record RestaurantDto(int Id, string Name, string Address, decimal MinOrderAmount, bool IsOpen);

public record SaveRestaurantDto(
    [StringLength(200, MinimumLength = 1)] string Address,
    [StringLength(100, MinimumLength = 2)] string Name,
    [Range(0, 1_000_000)] decimal MinOrderAmount,
    bool IsOpen);

public record DishDto(int Id, int RestaurantId, string Name, string? Description, decimal Price, int WeightGrams, bool IsAvailable);

public record SaveDishDto(
    [Range(1, int.MaxValue)] int RestaurantId,
    [StringLength(100, MinimumLength = 2)] string Name,
    [StringLength(500)] string? Description,
    [Range(0.01, 1_000_000)] decimal Price,
    [Range(1, 5000)] int WeightGrams,
    bool IsAvailable);

public static class MappingExtensions
{
    public static RestaurantDto ToDto(this Restaurant restaurant) =>
        new(restaurant.Id, restaurant.Name, restaurant.Address, restaurant.MinOrderAmount, restaurant.IsOpen);

    public static DishDto ToDto(this Dish dish) =>
        new(dish.Id, dish.RestaurantId, dish.Name, dish.Description, dish.Price, dish.WeightGrams, dish.IsAvailable);
}
