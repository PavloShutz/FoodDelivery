using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Features.Orders;
using FoodDelivery.DAL.Entities;

namespace FoodDelivery.Tests;

public class StartCookingHandlerTests : IDisposable
{
    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task Handle_OrderMeetsMinAmount_ChangesStatusToCooking()
    {
        // Arrange
        var restaurant = TestData.AddRestaurant(_db.Context, minOrderAmount: 300m);
        var dish = TestData.AddDish(_db.Context, restaurant, price: 150m);
        var customer = TestData.AddCustomer(_db.Context);
        var order = TestData.AddOrder(_db.Context, customer);
        order.Items.Add(new OrderItem { Dish = dish, Quantity = 2, UnitPrice = dish.Price });
        await _db.Context.SaveChangesAsync();

        var handler = new StartCookingHandler(_db.Context, TestData.CurrentUser(1, RoleNames.Staff));

        // Act
        await handler.Handle(new StartCookingCommand(order.Id), CancellationToken.None);

        // Assert
        _db.Context.ChangeTracker.Clear();
        var updated = await _db.Context.Orders.FindAsync(order.Id);
        Assert.NotNull(updated);
        Assert.Equal(OrderStatus.Cooking, updated.Status);
    }

    [Fact]
    public async Task Handle_OrderNotFound_ThrowsNotFound()
    {
        // Arrange
        var handler = new StartCookingHandler(_db.Context, TestData.CurrentUser(1, RoleNames.Staff));

        // Act + Assert
        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new StartCookingCommand(999), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_EmptyOrder_ThrowsBusinessRule()
    {
        // Arrange
        var customer = TestData.AddCustomer(_db.Context);
        var order = TestData.AddOrder(_db.Context, customer);
        await _db.Context.SaveChangesAsync();

        var handler = new StartCookingHandler(_db.Context, TestData.CurrentUser(1, RoleNames.Staff));

        // Act + Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            handler.Handle(new StartCookingCommand(order.Id), CancellationToken.None));
    }

    [Theory]
    [InlineData(300, 100, 2)]
    [InlineData(250, 249, 1)]
    public async Task Handle_TotalBelowMinOrderAmount_ThrowsBusinessRule(
        decimal minOrderAmount, decimal unitPrice, int quantity)
    {
        // Arrange
        var restaurant = TestData.AddRestaurant(_db.Context, minOrderAmount: minOrderAmount);
        var dish = TestData.AddDish(_db.Context, restaurant, price: unitPrice);
        var customer = TestData.AddCustomer(_db.Context);
        var order = TestData.AddOrder(_db.Context, customer);
        order.Items.Add(new OrderItem { Dish = dish, Quantity = quantity, UnitPrice = unitPrice });
        await _db.Context.SaveChangesAsync();

        var handler = new StartCookingHandler(_db.Context, TestData.CurrentUser(1, RoleNames.Staff));

        // Act + Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            handler.Handle(new StartCookingCommand(order.Id), CancellationToken.None));
    }
}
