using FoodDelivery.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Api.DIs;

public interface IDishNameChecker
{
    Task<bool> IsTakenAsync(int restaurantId, string name, int? excludeId, CancellationToken ct);
}

public class DishNameChecker(AppDbContext db) : IDishNameChecker
{
    public Task<bool> IsTakenAsync(int restaurantId, string name, int? excludeId, CancellationToken ct)
    {
        return db.Dishes.AnyAsync(d => d.RestaurantId == restaurantId
                             && d.Name == name
                             && d.Id != excludeId, ct);
    }
}