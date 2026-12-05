using System.ComponentModel.DataAnnotations;

namespace FocusFlow.Web.Features.Auth.DTOs;

public sealed record UserRequestDTO
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "The password is required.")]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "The password must be between 8 and 128 characters long.")]
    public string Password { get; set; } = string.Empty;
}
