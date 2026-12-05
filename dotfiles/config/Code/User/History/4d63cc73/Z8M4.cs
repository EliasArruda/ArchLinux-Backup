using Flowly.Features.Auth.DTOs;

namespace Flowly.Features.Auth.Services;

public interface IAuthService
{
    Task CreateUserAsync(CreateRequestDto request);
}
