using System.ComponentModel.DataAnnotations;
using FocusFlow.Web.Features.Auth.DTOs.CustomValidation;

namespace FocusFlow.Web.Features.Auth.DTOs;

public sealed record UserRequestDTO
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "The password is required.")]
    [StrongPassword]
    public string Password { get; set; } = string.Empty;
}
