using Flowly.Features.Auth.DTOs;
using Microsoft.AspNetCore.Identity;

namespace Flowly.Features.Auth.Services;

public interface IAuthService
{
    Task<IdentityResult> CreateUserAsync(CreateRequestDto request);
    Task<IdentityResult> LoginUserAsync(LoginRequestDto request);
}
