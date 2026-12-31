using System.Security.Claims;
using FoodDelivery.BLL.Common;

namespace FoodDelivery.Api.Auth;

public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal Principal =>
        accessor.HttpContext?.User ?? throw new InvalidOperationException("Немає поточного HTTP-запиту");

    public int UserId => Principal.GetUserId();

    public string Role => Principal.FindFirstValue(AppClaims.Role) ?? string.Empty;
}
