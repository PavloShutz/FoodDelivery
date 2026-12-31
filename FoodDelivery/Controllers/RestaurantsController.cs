using FoodDelivery.Api.Auth;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.BLL.Features.Restaurants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

[ApiController]
[Route("api/restaurants")]
[Authorize(Policy = Policies.AdminOnly)]
public class RestaurantsController(IMediator mediator) : ControllerBase
{
    // GET /api/restaurants
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RestaurantDto>>> GetAll(CancellationToken ct) =>
        await mediator.Send(new GetRestaurantsQuery(), ct);

    // GET /api/restaurants/{id}
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RestaurantDto>> GetById(int id, CancellationToken ct) =>
        await mediator.Send(new GetRestaurantByIdQuery(id), ct);

    // GET /api/restaurants/{id}/dishes
    [HttpGet("{id:int}/dishes")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<DishDto>>> GetDishes(int id, CancellationToken ct) =>
        await mediator.Send(new GetRestaurantDishesQuery(id), ct);

    // GET /api/restaurants/open
    [HttpGet("open")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RestaurantDto>>> GetOpen(CancellationToken ct) =>
        await mediator.Send(new GetOpenRestaurantsQuery(), ct);

    // POST /api/restaurants
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RestaurantDto>> Create(SaveRestaurantDto dto, CancellationToken ct)
    {
        var restaurant = await mediator.Send(new CreateRestaurantCommand(dto), ct);
        return CreatedAtAction(nameof(GetById), new { id = restaurant.Id }, restaurant);
    }

    // PUT /api/restaurants/{id}
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, SaveRestaurantDto dto, CancellationToken ct)
    {
        await mediator.Send(new UpdateRestaurantCommand(id, dto), ct);
        return NoContent();
    }

    // DELETE /api/restaurants/{id}
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await mediator.Send(new DeleteRestaurantCommand(id), ct);
        return NoContent();
    }
}
