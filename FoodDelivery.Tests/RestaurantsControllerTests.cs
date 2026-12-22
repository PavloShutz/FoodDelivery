using FoodDelivery.Api.Controllers;
using FoodDelivery.Api.Dtos;
using FoodDelivery.DAL.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Tests;

public class RestaurantsControllerTests
{
    [Fact]
    public async Task Create_WithDuplicateRestaurantName_ReturnsConflict()
    {
        using var fixture = new TestDbFixture();
        var db = fixture.Context;

        db.Restaurants.Add(new Restaurant
        {
            Name = "Sushi Bar",
            Address = "River Rd 3",
            MinOrderAmount = 300m,
            IsOpen = true
        });
        await db.SaveChangesAsync();

        var controller = new RestaurantsController(db);
        var dto = new SaveRestaurantDto("Park Ave 9", "Sushi Bar", 250m, true);

        var result = await controller.Create(dto, CancellationToken.None);

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status409Conflict, objectResult.StatusCode);
    }
}
