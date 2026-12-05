using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace BlazorAprende.Security;

public class CustomAuthProvider(
    IHttpContextAccessor httpContextAccessor
) : AuthenticationStateProvider
{
    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var user = httpContextAccessor.HttpContext?.User;

        if (user == null || !user.Identity!.IsAuthenticated)
            return Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())));

        return Task.FromResult(new AuthenticationState(user));
    }

    public void NotifyUserAuthentication()
    {
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }
}