using System.ComponentModel.DataAnnotations;

namespace AuryNotes.Web.Features.Auth.DTOs.CustomValidation;

public class StrongPasswordAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string password)
            return new ValidationResult("Invalid password");

        if (password.Length < 8)
            return new ValidationResult("The password must be at least 8 characters long");

        if (!password.Any(char.IsUpper))
            return new ValidationResult("The password needs an uppercase letter");

        if (!password.Any(char.IsLower))
            return new ValidationResult("The password needs a lowercase letter");

        if (!password.Any(char.IsDigit))
            return new ValidationResult("The password needs a number");

        if (!password.Any(c => !char.IsAsciiLetterOrDigit(c)))
            return new ValidationResult("The password requires a special character");

        return ValidationResult.Success;
    }
}
