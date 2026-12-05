using System.ComponentModel.DataAnnotations;

namespace Flowly.Features.Auth.DTOs;

public sealed record LoginRequestDto(
    [Required]
);
