using Flowly.Features.Auth.DTOs;
using Flowly.Infrastructure.Models.Identity;
using Microsoft.AspNetCore.Identity;

namespace Flowly.Features.Auth.Services;

public class AuthService(UserManager<ApplicationUser> _user, SignInManager<ApplicationUser> _sign) : IAuthService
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

    public async Task<IdentityResult> LoginUserAsync(LoginRequestDto request)
    {
        var user = await _user.FindByEmailAsync(request.Email);
        if (user is null)
            return IdentityResult.Failed();

        return await _sign.PasswordSignInAsync(
            user,
            request.Password,
            isPersistent: true,
            lockoutOnFailure: true
        );
    }
}
