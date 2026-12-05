using System.ComponentModel.DataAnnotations;

namespace FocusFlow.Web.Features.Auth.DTOs;

public sealed record UserRequestDTO
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
}
