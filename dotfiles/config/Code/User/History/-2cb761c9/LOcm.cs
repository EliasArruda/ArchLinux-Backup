namespace Flowly.Extensions;

public static class EndpointsExtension
{
    public static WebApplication AddEndpoints(this WebApplication app, IServiceCollection service)
    {
        service.AddHttpClient("Flowly", client =>
        {
            client.BaseAddress = new Uri("http://localhost:5076/");
        });
        return app;
    }
}
