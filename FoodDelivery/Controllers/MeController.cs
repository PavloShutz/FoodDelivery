using FoodDelivery.BLL.Dtos;
using FoodDelivery.BLL.Features.Me;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

[ApiController]
[Route("api/me")]
[Authorize]
public class MeController(IMediator mediator) : ControllerBase
{
    // GET /api/me
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<MeDto>> Get(CancellationToken ct) =>
        await mediator.Send(new GetMeQuery(), ct);
}
