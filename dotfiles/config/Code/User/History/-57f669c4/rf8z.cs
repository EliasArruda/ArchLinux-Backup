using Subscrify.Application.Services;
using Subscrify.Infrastructure.Repository;

namespace Subscrify.Application.DependencyInjection;

public static class ServicesExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection _services)
    {
        _services.AddScoped<IAuthRepository, AuthService>();
        return _services;
    }
}
