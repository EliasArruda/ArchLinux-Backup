using Subscrify.Infrastructure.Identity.Entities;

namespace Subscrify.Infrastructure.DependencyInjection;

public static class ServicesExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection _services)
    {
        _services.AddIdentity<ApplicationUser, ApplicationRole>();
        _services.AddCascadingAuthenticationState();
        return _services;
    }
}
