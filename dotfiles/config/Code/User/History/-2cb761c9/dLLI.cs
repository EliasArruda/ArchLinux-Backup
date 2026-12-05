namespace Flowly.Extensions;

public static class EndpointsExtension
{
    public static WebApplication AddEndpoints(this WebApplication app, IServiceCollection service)
    {
        service.AddHttpClient("Flowly");
        return app;
    }
}
