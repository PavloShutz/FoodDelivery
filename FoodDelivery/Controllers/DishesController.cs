using FoodDelivery.Api.DIs;
using FoodDelivery.Api.Dtos;
using FoodDelivery.Api.Errors;
using FoodDelivery.Api.Extensions;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Api.Controllers;

[ApiController]
[Route("api/dishes")]
public class DishesController(AppDbContext db, IDishNameChecker checker) : ControllerBase
{
    // GET /api/dishes?restaurantId=2&search=піца&onlyAvailable=true&sortBy=price&desc=true&page=1
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<DishListItemDto>>> GetAll([FromQuery] DishQuery query, CancellationToken ct)
    {
        IQueryable<Dish> dishes = db.Dishes;

        if (query.RestaurantId is not null)
        {
            dishes = dishes.Where(d => d.RestaurantId == query.RestaurantId);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLower();
            dishes = dishes.Where(d => d.Name.ToLower().Contains(search));
        }

        if (query.OnlyAvailable)
        {
            dishes = dishes.Where(d => d.IsAvailable);
        }

        dishes = (query.SortBy, query.Desc) switch
        {
            ("price", false) => dishes.OrderBy(d => d.Price).ThenBy(d => d.Id),
            ("price", true) => dishes.OrderByDescending(d => d.Price).ThenBy(d => d.Id),
            (_, true) => dishes.OrderByDescending(d => d.Name).ThenBy(d => d.Id),
            _ => dishes.OrderBy(d => d.Name).ThenBy(d => d.Id),
        };

        return await dishes
            .Select(d => new DishListItemDto(
                d.Id, d.Name, d.Restaurant.Name, d.Price, d.WeightGrams, d.IsAvailable))
            .ToPagedResultAsync(query, ct);
    }

    // GET /api/dishes/{id}
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DishDetailsDto>> GetById(int id, CancellationToken ct)
    {
        var dish = await db.Dishes
            .Where(d => d.Id == id)
            .Select(d => new DishDetailsDto(
                d.Id, d.Name, d.Description, d.Price, d.WeightGrams, d.IsAvailable,
                d.RestaurantId, d.Restaurant.Name))
            .FirstOrDefaultAsync(ct);

        return dish ?? throw new NotFoundException("Страва", id);
    }

    // POST /api/dishes
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DishDto>> Create(SaveDishDto dto, CancellationToken ct)
    {
        if (!await db.Restaurants.AnyAsync(r => r.Id == dto.RestaurantId, ct))
        {
            throw new NotFoundException("Ресторан", dto.RestaurantId);
        }

        if (await checker.IsTakenAsync(dto.RestaurantId, dto.Name, null, ct))
        {
            throw new ConflictException($"У цьому ресторані вже є страва з назвою \"{dto.Name}\"");
        }

        var dish = new Dish
        {
            RestaurantId = dto.RestaurantId,
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            WeightGrams = dto.WeightGrams,
            IsAvailable = dto.IsAvailable
        };
        db.Dishes.Add(dish);
        await db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = dish.Id }, dish.ToDto());
    }

    // PUT /api/dishes/{id}
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, SaveDishDto dto, CancellationToken ct)
    {
        var dish = await db.Dishes.FindAsync([id], ct)
            ?? throw new NotFoundException("Страва", id);

        if (!await db.Restaurants.AnyAsync(r => r.Id == dto.RestaurantId, ct))
        {
            throw new NotFoundException("Ресторан", dto.RestaurantId);
        }

        if (await checker.IsTakenAsync(dto.RestaurantId, dto.Name, id, ct))
        {
            throw new ConflictException($"У цьому ресторані вже є страва з назвою \"{dto.Name}\"");
        }

        dish.RestaurantId = dto.RestaurantId;
        dish.Name = dto.Name;
        dish.Description = dto.Description;
        dish.Price = dto.Price;
        dish.WeightGrams = dto.WeightGrams;
        dish.IsAvailable = dto.IsAvailable;
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    // DELETE /api/dishes/{id}
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var dish = await db.Dishes.FindAsync([id], ct)
            ?? throw new NotFoundException("Страва", id);

        if (await db.OrderItems.AnyAsync(i => i.DishId == id, ct))
        {
            throw new ConflictException("Неможливо видалити страву, яка є в замовленнях");
        }

        db.Dishes.Remove(dish);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
