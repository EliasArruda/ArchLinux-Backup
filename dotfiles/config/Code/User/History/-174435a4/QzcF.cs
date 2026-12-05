using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace BlazorAprende.Security;

public class HttpContextAuthenticationProvider(IHttpContextAccessor _httpContextAccessor) : AuthenticationStateProvider
{
    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var user = _httpContextAccessor.HttpContext!.User ?? new ClaimsPrincipal();
        return Task.FromResult(new AuthenticationState(user));
    }
}