using Flowly.Features.Auth.DTOs;
using Flowly.Infrastructure.Models.Identity;
using Microsoft.AspNetCore.Identity;

namespace Flowly.Features.Auth.Services;

public class AuthService(UserManager<ApplicationUser> _user) : IAuthService
{
    public async Task<IdentityResult> CreateUserAsync(CreateRequestDto request)
    {
        ApplicationUser user = new()
        {
            DisplayName = $"{request.FirstName} {request.LastName}",
            UserName = request.Email,
            Email = request.Email,
        };

        return await _user.CreateAsync(user, request.Password);
    }

    public Task<IdentityResult> LoginUserAsync(LoginRequestDto request)
    {
        throw new NotImplementedException();
    }
}
