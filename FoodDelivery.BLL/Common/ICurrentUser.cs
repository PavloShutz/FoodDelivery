using FoodDelivery.DAL.Entities;

namespace FoodDelivery.BLL.Common;

// Поточний користувач. Використовується лише в обробниках ендпоінтів з [Authorize]
public interface ICurrentUser
{
    int UserId { get; }
    string Role { get; }
}

public static class CurrentUserExtensions
{
    public static bool IsStaff(this ICurrentUser user) =>
        user.Role is RoleNames.Staff or RoleNames.Admin;
}
