using FoodDelivery.Api.Dtos;
using FoodDelivery.DAL.Entities;

namespace FoodDelivery.Tests;

public class MappingExtensionsTests
{
    [Fact]
    public void ToDto_MapsRestaurantAndDishPropertiesCorrectly()
    {
        var restaurant = new Restaurant
        {
            Id = 7,
            Name = "Bistro Kyiv",
            Address = "Khreshchatyk 10",
            MinOrderAmount = 250.50m,
            IsOpen = true
        };

        var dish = new Dish
        {
            Id = 42,
            RestaurantId = restaurant.Id,
            Name = "Borscht",
            Description = "Traditional Ukrainian soup",
            Price = 145.00m,
            WeightGrams = 350,
            IsAvailable = false
        };

        var restaurantDto = restaurant.ToDto();
        var dishDto = dish.ToDto();

        Assert.Equal(new RestaurantDto(7, "Bistro Kyiv", "Khreshchatyk 10", 250.50m, true), restaurantDto);
        Assert.Equal(new DishDto(42, 7, "Borscht", "Traditional Ukrainian soup", 145.00m, 350, false), dishDto);
    }
}
