using System.ComponentModel.DataAnnotations;

namespace Flowly.Features.Auth.DTOs;

public record CreateRequestDto(
    [Required]
    string FullName,

    [Required, EmailAddress]
    string Email,

    [Required,MinLength(8)]
    string Password
);
