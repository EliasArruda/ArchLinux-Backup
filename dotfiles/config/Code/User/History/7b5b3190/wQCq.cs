using Flowly.Features.Auth.Services;

namespace Flowly.Extensions;

public static class DependencyExtension
{
    public static IServiceCollection AddDependency(this IServiceCollection services)
    {
        services.AddScoped<HttpClient>(client => new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5076")
        });
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}
