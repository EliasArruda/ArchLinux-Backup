using System.ComponentModel.DataAnnotations;
using Flowly.Features.Auth.CustomAnnotation;

namespace Flowly.Features.Auth.DTOs;

public record CreateRequestDto(
    [Required]
    string FullName,

    [Required, EmailAddress]
    string Email,

    [PasswordAnnotation]
    string Password
);
