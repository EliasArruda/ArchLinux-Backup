using Flowly.Features.Auth.DTOs;
using Flowly.Infrastructure.Models.Identity;
using Microsoft.AspNetCore.Identity;

namespace Flowly.Features.Auth.Services;

public class AuthService(HttpClient http, UserManager<ApplicationUser> _user) : IAuthService
{
    public async Task CreateUserAsync(CreateRequestDto request)
    {
        ApplicationUser user = new()
        {
            UserName = request.Email,
            Email = request.Email,
        };

    }
}
