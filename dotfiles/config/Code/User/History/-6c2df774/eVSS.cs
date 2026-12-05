using System.ComponentModel.DataAnnotations;

namespace Flowly.Shared.Custom;

public class PasswordAnnotation : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        return base.IsValid(value, validationContext);
    }
}
