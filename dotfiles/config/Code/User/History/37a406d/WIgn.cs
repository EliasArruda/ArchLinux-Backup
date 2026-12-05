using System.ComponentModel.DataAnnotations;

namespace FocusFlow.Web.Features.Auth.DTOs.CustomValidation;

public class StrongPasswordAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        return base.IsValid(value);
    }
}
