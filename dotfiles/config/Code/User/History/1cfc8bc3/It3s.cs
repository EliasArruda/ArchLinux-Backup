using Microsoft.AspNetCore.Routing;

namespace Flowly.Infrastructure.Endpoints.Auth;

public static class AuthEndpoint
{
    public static IEndpointRouteBuilder MapAuthEndpoint(
        this IEndpointRouteBuilder app
    )
    {
        return app;
    }
}
