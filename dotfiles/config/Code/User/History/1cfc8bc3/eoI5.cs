using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Flowly.Infrastructure.Endpoints.Auth;

public static class AuthEndpoint
{
    public static IEndpointRouteBuilder MapAuthEndpoint(
        this IEndpointRouteBuilder app
    )
    {
        var router = app.MapGroup("/api/auth");

        router.MapPost("/register", async () =>
        {
            return Results.Ok("Esta chegando aqui");
        });
        return app;
    }
}
