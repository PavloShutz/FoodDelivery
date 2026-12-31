using System.ComponentModel.DataAnnotations;
using FoodDelivery.BLL.Common;

namespace FoodDelivery.BLL.Dtos;

public record DishListItemDto(
    int Id,
    string Name,
    string RestaurantName,
    decimal Price,
    int WeightGrams,
    bool IsAvailable);

public record DishDetailsDto(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    int WeightGrams,
    bool IsAvailable,
    int RestaurantId,
    string RestaurantName);

public class DishQuery : PageQuery
{
    public int? RestaurantId { get; set; }

    [StringLength(100)]
    public string? Search { get; set; }

    public bool OnlyAvailable { get; set; }

    [RegularExpression("^(name|price)$", ErrorMessage = "sortBy: name або price")]
    public string? SortBy { get; set; }

    public bool Desc { get; set; }
}
