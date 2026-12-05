using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;

namespace Flowly.Features.Auth.DTOs;

public sealed record LoginRequestDto(
    [Required]
    string Email,

    [PasswordAnnotation]
    string Password
);
