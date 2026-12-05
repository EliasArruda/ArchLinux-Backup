using System.ComponentModel.DataAnnotations;

namespace FocusFlow.Web.Features.Auth.DTOs.CustomValidation;

public class StrongPasswordAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string password)
            return base.IsValid(value, validationContext);
    }
}
