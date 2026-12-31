using FoodDelivery.Api.Auth;
using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.BLL.Features.Customers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

[ApiController]
[Route("api/customers")]
[Authorize(Policy = Policies.StaffOnly)]
public class CustomersController(IMediator mediator) : ControllerBase
{
    // GET /api/customers?page=1
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedResult<CustomerListItemDto>>> GetAll([FromQuery] PageQuery query, CancellationToken ct) =>
        await mediator.Send(new GetCustomersQuery(query), ct);
}
