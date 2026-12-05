using Flowly.Features.Auth.DTOs;

namespace Flowly.Features.Auth.Services;

public interface IAuthService
{
    Task<string> CreateUserAsync(CreateRequestDto request);
}
