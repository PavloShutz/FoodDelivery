using FoodDelivery.BLL.Dtos;
using FoodDelivery.BLL.Features.Orders;
using FoodDelivery.DAL.Entities;

namespace FoodDelivery.Tests;

public class GetOrdersHandlerTests : IDisposable
{
    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task Handle_Customer_ReturnsOnlyOwnOrders()
    {
        // Arrange: два замовлення поточного клієнта й одне чуже
        var me = TestData.AddCustomer(_db.Context, userId: 10);
        var own1 = TestData.AddOrder(_db.Context, me);
        var own2 = TestData.AddOrder(_db.Context, me);
        TestData.AddOrder(_db.Context, TestData.AddCustomer(_db.Context, userId: 20));
        await _db.Context.SaveChangesAsync();

        var handler = new GetOrdersHandler(_db.Context, TestData.CurrentUser(10, RoleNames.Customer));

        // Act
        var result = await handler.Handle(new GetOrdersQuery(new OrderQuery()), CancellationToken.None);

        // Assert
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(new[] { own1.Id, own2.Id }, result.Items.Select(o => o.Id).Order());
    }

    [Fact]
    public async Task Handle_Staff_ReturnsAllOrders()
    {
        // Arrange
        TestData.AddOrder(_db.Context, TestData.AddCustomer(_db.Context, userId: 10));
        TestData.AddOrder(_db.Context, TestData.AddCustomer(_db.Context, userId: 20));
        TestData.AddOrder(_db.Context, TestData.AddCustomer(_db.Context));
        await _db.Context.SaveChangesAsync();

        var handler = new GetOrdersHandler(_db.Context, TestData.CurrentUser(1, RoleNames.Staff));

        // Act
        var result = await handler.Handle(new GetOrdersQuery(new OrderQuery()), CancellationToken.None);

        // Assert
        Assert.Equal(3, result.TotalCount);
    }
}
