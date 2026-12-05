using System.ComponentModel.DataAnnotations;
using Flowly.Features.Auth.CustomAnnotation;

namespace Flowly.Features.Auth.DTOs;

public sealed record LoginRequestDto(
    [Required(ErrorMessage = "Email required"), EmailAddress]
    string Email,

    [PasswordAnnotation]
    string Password
);
