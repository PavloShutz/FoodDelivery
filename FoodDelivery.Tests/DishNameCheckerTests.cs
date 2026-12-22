using FoodDelivery.Api.DIs;
using FoodDelivery.DAL.Entities;

namespace FoodDelivery.Tests;

public class DishNameCheckerTests
{
    [Fact]
    public async Task IsTakenAsync_SameNameDifferentCase_ReturnsTrue()
    {
        using var fixture = new TestDbFixture();
        var db = fixture.Context;

        var restaurant = new Restaurant
        {
            Name = "Napoli Pizza",
            Address = "Main St 1",
            MinOrderAmount = 100m,
            IsOpen = true
        };
        db.Restaurants.Add(restaurant);
        await db.SaveChangesAsync();

        db.Dishes.Add(new Dish
        {
            RestaurantId = restaurant.Id,
            Name = "Margherita",
            Price = 180m,
            WeightGrams = 450,
            IsAvailable = true
        });
        await db.SaveChangesAsync();

        var checker = new DishNameChecker(db);

        var isTaken = await checker.IsTakenAsync(restaurant.Id, "margherita", null, CancellationToken.None);

        Assert.True(isTaken);
    }
}
