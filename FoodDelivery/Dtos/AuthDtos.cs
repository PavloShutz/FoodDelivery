using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Api.Dtos;

public record RegisterDto(
    [EmailAddress, StringLength(100)] string Email,
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Пароль має містити щонайменше 8 символів")] string Password,
    [StringLength(100, MinimumLength = 2)] string FullName,
    [RegularExpression(@"^\+380\d{9}$", ErrorMessage = "Телефон має бути у форматі +380XXXXXXXXX")] string Phone,
    [StringLength(200, MinimumLength = 5)] string DefaultAddress) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FullName.Trim().Length < 2)
        {
            yield return new ValidationResult(
                "Ім'я має містити щонайменше 2 символи",
                [nameof(FullName)]);
        }

        if (DefaultAddress.Trim().Length < 5)
        {
            yield return new ValidationResult(
                "Адреса за замовчуванням має містити щонайменше 5 символів",
                [nameof(DefaultAddress)]);
        }
    }
}

public record LoginDto(
    [EmailAddress] string Email,
    string Password);

public record TokenDto(string AccessToken, DateTime ExpiresAt);
