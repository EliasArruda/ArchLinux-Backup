namespace Flowly.Features.Auth.DTOs;

public record CreateRequestDto(
    string FullName,
    string Email,
    string Password
);
