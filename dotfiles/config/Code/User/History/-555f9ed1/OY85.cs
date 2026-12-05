using System.ComponentModel.DataAnnotations;

namespace Flowly.Features.Auth.CustomAnnotation;

public class PasswordAnnotation : ValidationAttribute
{
    public int MinimumLength { get; set; } = 8;
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string password || string.IsNullOrWhiteSpace(password))
            return new ValidationResult("Password is required.", [validationContext.MemberName!]);

        if (password.Length < MinimumLength)
            return new ValidationResult($"Minimum {MinimumLength} characters.", [validationContext.MemberName!]);

        if (!password.Any(char.IsUpper))
            return new ValidationResult("Add an uppercase letter.", [validationContext.MemberName!]);

        if (!password.Any(char.IsLower))
            return new ValidationResult("Add a lowercase letter.", [validationContext.MemberName!]);

        if (!password.Any(char.IsDigit))
            return new ValidationResult("Add a number.", [validationContext.MemberName!]);

        if (!password.Any(c => !char.IsLetterOrDigit(c)))
            return new ValidationResult("Add a special character.", [validationContext.MemberName!]);

        return ValidationResult.Success;
    }
}
