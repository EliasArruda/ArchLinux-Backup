namespace FocusFlow.Web.Features.Auth.DTOs;

public record UserRequestDTO(
    string Username,
    string Email,
    string Password
);
