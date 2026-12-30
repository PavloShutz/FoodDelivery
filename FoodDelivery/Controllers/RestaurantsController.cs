using FoodDelivery.Api.Dtos;
using FoodDelivery.Api.Errors;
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
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RestaurantDto>>> GetAll(CancellationToken ct)
    {
        return await db.Restaurants
            .OrderBy(r => r.MinOrderAmount)
            .Select(r => new RestaurantDto(r.Id, r.Name, r.Address, r.MinOrderAmount, r.IsOpen))
            .ToListAsync(ct);
    }

    // GET /api/restaurants/{id}
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RestaurantDto>> GetById(int id, CancellationToken ct)
    {
        var restaurant = await db.Restaurants.FindAsync([id], ct)
            ?? throw new NotFoundException("Ресторан", id);

        return restaurant.ToDto();
    }

    // GET /api/restaurants/{id}/dishes
    [HttpGet("{id:int}/dishes")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<DishDto>>> GetDishes(int id, CancellationToken ct)
    {
        if (!await db.Restaurants.AnyAsync(r => r.Id == id, ct))
        {
            throw new NotFoundException("Ресторан", id);
        }

        return await db.Dishes
            .Where(d => d.RestaurantId == id)
            .OrderByDescending(d => d.Price)
            .Select(d => new DishDto(d.Id, d.RestaurantId, d.Name, d.Description, d.Price, d.WeightGrams, d.IsAvailable))
            .ToListAsync(ct);
    }

    // GET /api/restaurants/open
    [HttpGet("open")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RestaurantDto>>> GetOpen(CancellationToken ct)
    {
        return await db.Restaurants
            .Where(r => r.IsOpen)
            .OrderBy(r => r.MinOrderAmount)
            .Select(r => new RestaurantDto(r.Id, r.Name, r.Address, r.MinOrderAmount, r.IsOpen))
            .ToListAsync(ct);
    }

    // POST /api/restaurants
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RestaurantDto>> Create(SaveRestaurantDto dto, CancellationToken ct)
    {
        if (await db.Restaurants.AnyAsync(r => r.Name == dto.Name, ct))
        {
            throw new ConflictException($"Ресторан із назвою \"{dto.Name}\" уже існує");
        }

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
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, SaveRestaurantDto dto, CancellationToken ct)
    {
        var restaurant = await db.Restaurants.FindAsync([id], ct)
            ?? throw new NotFoundException("Ресторан", id);

        if (await db.Restaurants.AnyAsync(r => r.Name == dto.Name && r.Id != id, ct))
        {
            throw new ConflictException($"Ресторан із назвою \"{dto.Name}\" уже існує");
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
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var restaurant = await db.Restaurants.FindAsync([id], ct)
            ?? throw new NotFoundException("Ресторан", id);

        if (await db.Dishes.AnyAsync(d => d.RestaurantId == id, ct))
        {
            throw new ConflictException("Неможливо видалити ресторан, у якого є страви");
        }

        db.Restaurants.Remove(restaurant);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
