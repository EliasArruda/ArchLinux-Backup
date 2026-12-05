namespace Flowly.Features.Auth.Endpoints;

public static class AuthEndpoint
{
    public static IEndpointRouteBuilder MapAuthEndpoint(
        this IEndpointRouteBuilder app
    )
    {
        var router = app.MapGroup("/api/auth");
        return app;
    }
}
