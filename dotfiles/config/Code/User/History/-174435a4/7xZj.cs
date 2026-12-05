using Microsoft.AspNetCore.Components.Authorization;

namespace BlazorAprende.Security;

public class HttpContextAuthenticationProvider : AuthenticationStateProvider
{
    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {

    }
}