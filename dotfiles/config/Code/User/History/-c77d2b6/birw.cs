using Microsoft.AspNetCore.Components.Authorization;

namespace Subscrify.Infrastructure.Identity.Security;

public class HttpContextAuthenticationProvider(
    IHttpContextAccessor _context
) : AuthenticationStateProvider
{
    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var user =
    }
}