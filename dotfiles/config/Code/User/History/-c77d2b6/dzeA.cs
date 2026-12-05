using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace Subscrify.Infrastructure.Identity.Security;

public class HttpContextAuthenticationProvider(
    IHttpContextAccessor _context
) : AuthenticationStateProvider
{
    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var user = _context.HttpContext?.User ?? new ClaimsPrincipal();
        return Task.FromResult(new AuthenticationState(user));
    }
}