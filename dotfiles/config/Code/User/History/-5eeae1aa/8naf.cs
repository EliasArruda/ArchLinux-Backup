using System.ComponentModel.DataAnnotations;
using Flowly.Features.Auth.CustomAnnotation;

namespace Flowly.Features.Auth.DTOs;

public sealed record LoginRequestDto(
    [Required, EmailAddress]
    string Email,

    [PasswordAnnotation]
    string Password
);
