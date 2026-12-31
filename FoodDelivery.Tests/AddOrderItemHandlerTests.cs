using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.BLL.Features.Orders;
using FoodDelivery.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Tests;

public class AddOrderItemHandlerTests : IDisposable
{
    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task Handle_ValidDish_AddsItem()
    {
        // Arrange
        var restaurant = TestData.AddRestaurant(_db.Context);
        var dish = TestData.AddDish(_db.Context, restaurant, price: 185m);
        var customer = TestData.AddCustomer(_db.Context, userId: 10);
        var order = TestData.AddOrder(_db.Context, customer);
        await _db.Context.SaveChangesAsync();

        var handler = new AddOrderItemHandler(_db.Context, TestData.CurrentUser(10, RoleNames.Customer));

        // Act
        var result = await handler.Handle(
            new AddOrderItemCommand(order.Id, new AddOrderItemDto(dish.Id, 2)), CancellationToken.None);

        // Assert — читаємо з бази, а не з відстежених об'єктів
        _db.Context.ChangeTracker.Clear();
        var saved = await _db.Context.OrderItems.SingleAsync();
        Assert.Equal(result.Id, saved.Id);
        Assert.Equal(order.Id, saved.OrderId);
        Assert.Equal(dish.Id, saved.DishId);
        Assert.Equal(2, saved.Quantity);
        Assert.Equal(185m, saved.UnitPrice);
    }

    [Fact]
    public async Task Handle_OrderNotFound_ThrowsNotFound()
    {
        // Arrange
        var dish = TestData.AddDish(_db.Context);
        await _db.Context.SaveChangesAsync();

        var handler = new AddOrderItemHandler(_db.Context, TestData.CurrentUser(1, RoleNames.Staff));

        // Act + Assert
        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(
            new AddOrderItemCommand(999, new AddOrderItemDto(dish.Id, 1)), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_DishFromDifferentRestaurant_ThrowsBusinessRule()
    {
        // Arrange: у замовленні вже є страва з першого ресторану, додаємо страву з іншого
        var restaurant1 = TestData.AddRestaurant(_db.Context);
        var restaurant2 = TestData.AddRestaurant(_db.Context);
        var dish1 = TestData.AddDish(_db.Context, restaurant1, price: 120m);
        var dish2 = TestData.AddDish(_db.Context, restaurant2, price: 150m);

        var customer = TestData.AddCustomer(_db.Context, userId: 10);
        var order = TestData.AddOrder(_db.Context, customer);
        order.Items.Add(new OrderItem { Dish = dish1, Quantity = 1, UnitPrice = dish1.Price });
        await _db.Context.SaveChangesAsync();

        var handler = new AddOrderItemHandler(_db.Context, TestData.CurrentUser(10, RoleNames.Customer));

        // Act + Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() => handler.Handle(
            new AddOrderItemCommand(order.Id, new AddOrderItemDto(dish2.Id, 1)), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_UnavailableDish_ThrowsBusinessRule()
    {
        // Arrange
        var dish = TestData.AddDish(_db.Context, isAvailable: false);
        var customer = TestData.AddCustomer(_db.Context, userId: 10);
        var order = TestData.AddOrder(_db.Context, customer);
        await _db.Context.SaveChangesAsync();

        var handler = new AddOrderItemHandler(_db.Context, TestData.CurrentUser(10, RoleNames.Customer));

        // Act + Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() => handler.Handle(
            new AddOrderItemCommand(order.Id, new AddOrderItemDto(dish.Id, 1)), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ClosedRestaurant_ThrowsBusinessRule()
    {
        // Arrange
        var closedRestaurant = TestData.AddRestaurant(_db.Context, isOpen: false);
        var dish = TestData.AddDish(_db.Context, closedRestaurant, isAvailable: true);
        var customer = TestData.AddCustomer(_db.Context, userId: 10);
        var order = TestData.AddOrder(_db.Context, customer);
        await _db.Context.SaveChangesAsync();

        var handler = new AddOrderItemHandler(_db.Context, TestData.CurrentUser(10, RoleNames.Customer));

        // Act + Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() => handler.Handle(
            new AddOrderItemCommand(order.Id, new AddOrderItemDto(dish.Id, 1)), CancellationToken.None));
    }
}
