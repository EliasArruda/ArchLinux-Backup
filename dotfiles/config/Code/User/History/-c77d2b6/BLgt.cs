using Microsoft.AspNetCore.Components.Authorization;

namespace Subscrify.Infrastructure.Identity.Security;

public class HttpContextAuthenticationProvider : AuthenticationStateProvider
{
    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        throw new NotImplementedException();
    }
}