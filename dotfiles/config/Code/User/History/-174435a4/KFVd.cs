using Microsoft.AspNetCore.Components.Authorization;

namespace BlazorAprende.Security;

public class HttpContextAuthenticationProvider(IHttpContextAccessor _httpContextAccessor) : AuthenticationStateProvider
{
    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {

    }
}