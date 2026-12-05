using Subscrify.Infrastructure.Identity.Entities;

namespace Subscrify.Infrastructure.DependencyInjection;

public static class ServicesExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection _services)
    {
        _services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequiredLength = 8;
            options.Password.RequiredUniqueChars = 1;
        });
        _services.AddCascadingAuthenticationState();
        return _services;
    }
}
