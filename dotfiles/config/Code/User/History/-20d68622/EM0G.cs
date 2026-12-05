using System.ComponentModel.DataAnnotations;
using AuryNotes.Web.Features.Auth.DTOs.CustomValidation;

namespace AuryNotes.Web.Features.Auth.DTOs;

public sealed record UserRequestDto
{
    [Required]
    [MinLength(length: 3, ErrorMessage = "Minimum of 3 characters")]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StrongPassword]
    public string Password { get; set; } = string.Empty;
}
