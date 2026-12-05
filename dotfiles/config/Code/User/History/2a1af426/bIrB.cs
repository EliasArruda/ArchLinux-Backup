using Microsoft.AspNetCore.Components.Authorization;

namespace BlazorAprende.Security;

public class CustomAuthProvider(
    IHttpContextAccessor httpContextAccessor
) : AuthenticationStateProvider
{
    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        throw new NotImplementedException();
    }
}