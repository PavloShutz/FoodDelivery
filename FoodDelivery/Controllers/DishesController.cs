using FoodDelivery.Api.DIs;
using FoodDelivery.Api.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Api.Controllers;

[ApiController]
[Route("api/dishes")]
public class DishesController(AppDbContext db, IDishNameChecker checker) : ControllerBase
{
    // GET /api/dishes
    [HttpGet]
    public async Task<ActionResult<List<DishDto>>> GetAll(CancellationToken ct)
    {
        return await db.Dishes
            .OrderBy(d => d.Price)
            .Select(d => d.ToDto())
            .ToListAsync(ct);
    }

    // GET /api/dishes/{id}
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DishDto>> GetById(int id, CancellationToken ct)
    {
        var dish = await db.Dishes.FindAsync([id], ct);
        if (dish is null)
        {
            return NotFound();
        }

        return dish.ToDto();
    }

    // POST /api/dishes/
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DishDto>> Create(SaveDishDto dto, CancellationToken ct)
    {
        if (await checker.IsTakenAsync(dto.RestaurantId, dto.Name, null, ct))
        {
            return Problem(statusCode: StatusCodes.Status409Conflict,
                detail: "У цьому ресторані вже є страва з такою назвою.");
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
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, SaveDishDto dto, CancellationToken ct)
    {
        var dish = await db.Dishes.FindAsync([id], ct);
        if (dish is null)
        {
            return NotFound();
        }

        if (await checker.IsTakenAsync(dto.RestaurantId, dto.Name, id, ct))
        {
            return Problem(statusCode: StatusCodes.Status409Conflict,
                detail: "У цьому ресторані вже є страва з такою назвою.");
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
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var dish = await db.Dishes.FindAsync([id], ct);
        if (dish is null)
        {
            return NotFound();
        }

        db.Dishes.Remove(dish);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
