using Flowly.Features.Auth.Services;

namespace Flowly.Extensions;

public static class DependencyExtension
{
    public static IServiceCollection AddDependency(this IServiceCollection services)
    {
        services.AddSingleton<HttpClient>();
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}
