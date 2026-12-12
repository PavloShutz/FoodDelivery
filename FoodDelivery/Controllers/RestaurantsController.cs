using FoodDelivery.Api.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Api.Controllers;

[ApiController]
[Route("api/restaurants")]
public class RestaurantsController(AppDbContext db) : ControllerBase
{
    // GET /api/restaurants
    [HttpGet]
    public async Task<ActionResult<List<RestaurantDto>>> GetAll(CancellationToken ct)
    {
        return await db.Restaurants
            .OrderBy(r => r.MinOrderAmount)
            .Select(r => r.ToDto())
            .ToListAsync(ct);
    }

    // GET /api/restaurants/{id}
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RestaurantDto>> GetById(int id, CancellationToken ct)
    {
        var restaurant = await db.Restaurants.FindAsync([id], ct);
        return restaurant is null ? NotFound() : restaurant.ToDto();
    }

    // View restaurant menu
    // GET /api/restaurants/{id}/dishes
    [HttpGet("{id:int}/dishes")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<DishDto>>> GetDishes(int id, CancellationToken ct)
    {
        if (!await db.Restaurants.AnyAsync(r => r.Id == id, ct))
        {
            return NotFound();
        }

        return await db.Dishes
            .Where(d => d.RestaurantId == id)
            .OrderByDescending(d => d.Price)
            .Select(d => d.ToDto())
            .ToListAsync(ct);
    }

    // GET /api/restaurants/open
    [HttpGet("open")]
    public async Task<ActionResult<List<RestaurantDto>>> GetOpen(CancellationToken ct)
    {
        return await db.Restaurants
            .Where(r => r.IsOpen)
            .OrderBy(r => r.MinOrderAmount)
            .Select(r => r.ToDto())
            .ToListAsync(ct);
    }

    // POST /api/restaurants
    [HttpPost]
    public async Task<ActionResult<RestaurantDto>> Create(SaveRestaurantDto dto, CancellationToken ct)
    {
        var restaurant = new Restaurant
        {
            Name = dto.Name,
            Address = dto.Address,
            MinOrderAmount = dto.MinOrderAmount,
            IsOpen = dto.IsOpen
        };
        db.Restaurants.Add(restaurant);
        await db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = restaurant.Id }, restaurant.ToDto());
    }

    // PUT /api/restaurants/{id}
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, SaveRestaurantDto dto, CancellationToken ct)
    {
        var restaurant = await db.Restaurants.FindAsync([id], ct);
        if (restaurant is null)
        {
            return NotFound();
        }

        restaurant.Name = dto.Name;
        restaurant.Address = dto.Address;
        restaurant.MinOrderAmount = dto.MinOrderAmount;
        restaurant.IsOpen = dto.IsOpen;
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    // DELETE /api/restaurants/{id}
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var restaurant = await db.Restaurants.FindAsync([id], ct);
        if (restaurant is null)
        {
            return NotFound();
        }

        db.Restaurants.Remove(restaurant);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
