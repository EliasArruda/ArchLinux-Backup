using System.ComponentModel.DataAnnotations;

namespace Flowly.Shared.Custom;

public class PasswordAnnotation : ValidationAttribute
{
    public int MinimumLength { get; set; } = 8;
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string password || !string.IsNullOrWhiteSpace(password))
            return new ValidationResult("");

        if (password.Length < 8)
            return new ValidationResult("");

        if (!password.Any(char.IsUpper))
            return new ValidationResult("");

        if (!password.Any(char.IsDigit))
            return new ValidationResult("");

        if (!password.Any(char.IsLower))
            return new ValidationResult("");

        if (!password.Any(char.IsUpper))
            return new ValidationResult("");

        if (!password.Any(c => !char.IsLetterOrDigit(c)))
            return new ValidationResult("");
        return ValidationResult.Success;
    }
}
