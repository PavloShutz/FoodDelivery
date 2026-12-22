using FoodDelivery.Api.Controllers;
using FoodDelivery.Api.DIs;
using FoodDelivery.Api.Dtos;
using FoodDelivery.DAL.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Tests;

public class DishesControllerTests
{
    [Fact]
    public async Task Create_WhenDishNameAlreadyExistsInSameRestaurant_ReturnsConflict()
    {
        using var fixture = new TestDbFixture();
        var db = fixture.Context;

        var restaurant = new Restaurant
        {
            Name = "Pasta House",
            Address = "Central Ave 5",
            MinOrderAmount = 200m,
            IsOpen = true
        };
        db.Restaurants.Add(restaurant);
        await db.SaveChangesAsync();

        db.Dishes.Add(new Dish
        {
            RestaurantId = restaurant.Id,
            Name = "Carbonara",
            Price = 220m,
            WeightGrams = 320,
            IsAvailable = true
        });
        await db.SaveChangesAsync();

        var controller = new DishesController(db, new DishNameChecker(db));
        var dto = new SaveDishDto(restaurant.Id, "Carbonara", "Duplicate dish", 230m, 320, true);

        var result = await controller.Create(dto, CancellationToken.None);

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status409Conflict, objectResult.StatusCode);
    }

    [Fact]
    public async Task Create_WithNegativePrice_ReturnsBadRequest()
    {
        using var fixture = new TestDbFixture();
        var db = fixture.Context;

        var restaurant = new Restaurant
        {
            Name = "Burger Lab",
            Address = "Oak St 12",
            MinOrderAmount = 150m,
            IsOpen = true
        };
        db.Restaurants.Add(restaurant);
        await db.SaveChangesAsync();

        var controller = new DishesController(db, new DishNameChecker(db));
        var dto = new SaveDishDto(restaurant.Id, "Classic Burger", "Invalid price", -50m, 280, true);

        var result = await controller.Create(dto, CancellationToken.None);

        Assert.IsType<BadRequestResult>(result.Result, exactMatch: false);
    }
}
