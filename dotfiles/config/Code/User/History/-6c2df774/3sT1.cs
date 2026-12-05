using System.ComponentModel.DataAnnotations;

namespace Flowly.Shared.Custom;

public class PasswordAnnotation : ValidationAttribute
{
    public int MinimumLength { get; set; } = 8;
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string password || !string.IsNullOrWhiteSpace(password))
            return new ValidationResult("");
        return ValidationResult.Success;
    }
}
