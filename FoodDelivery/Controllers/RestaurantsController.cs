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
    private readonly AppDbContext db = db;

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
    public async Task<ActionResult<RestaurantDto>> GetById(int id, CancellationToken ct)
    {
        var restaurant = await db.Restaurants.FindAsync([id], ct);
        return restaurant is null ? NotFound() : restaurant.ToDto();
    }

    // POST /api/restaurants
    [HttpPost]
    public async Task<ActionResult<RestaurantDto>> Create(SaveRestaurantDto dto, CancellationToken ct)
    {
        var restaurant = new Restaurant
        {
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
    public async Task<IActionResult> Update(int id, SaveRestaurantDto dto, CancellationToken ct)
    {
        var restaurant = await db.Restaurants.FindAsync([id], ct);
        if (restaurant is null)
        {
            return NotFound();
        }

        restaurant.Address = dto.Address;
        restaurant.MinOrderAmount = dto.MinOrderAmount;
        restaurant.IsOpen = dto.IsOpen;
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    // DELETE /api/restaurants/{id}
    [HttpDelete("{id:int}")]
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
