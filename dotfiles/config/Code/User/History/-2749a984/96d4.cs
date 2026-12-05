using System.ComponentModel.DataAnnotations;
using Subscrify.Application.Common.Auth.Constants;

namespace Subscrify.Application.DTOs.Auth;

public record AuthUserLoginDto : IAuth
{
    [Required(ErrorMessage = AuthMessage.FieldRequired)]
    [EmailAddress(ErrorMessage = "The field must be a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = AuthMessage.FieldsCorrectly)]
    [RegularExpression(
    @"^(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9\s]).{8,}$",
    ErrorMessage = "Invalid password")]
    public string Password { get; set; } = string.Empty;
}