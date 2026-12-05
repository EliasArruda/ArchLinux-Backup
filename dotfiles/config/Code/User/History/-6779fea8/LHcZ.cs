using Flowly.Features.Auth.DTOs;
using Flowly.Infrastructure.Models.Identity;
using Microsoft.AspNetCore.Identity;

namespace Flowly.Features.Auth.Services;

public class AuthService(HttpClient http, UserManager<ApplicationUser> _user) : IAuthService
{
    public async Task<IEnumerable<IdentityError>> CreateUserAsync(CreateRequestDto request)
    {

        ApplicationUser user = new()
        {
            DisplayName = $"{request.FirstName} {request.LastName}",
            UserName = request.Email,
            Email = request.Email,
        };

        var result = await _user.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return result.Errors;
        return result.Succeeded
    }
}
