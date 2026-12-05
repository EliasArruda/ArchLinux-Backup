using Flowly.Infrastructure.Endpoints.Auth;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Flowly.Infrastructure.Extensions;

public static class EndpointsExtension
{
    public static WebApplication AddEndpoints(this WebApplication app)
    {
        app.MapAuthEndpoint();
        return app;
    }
}
