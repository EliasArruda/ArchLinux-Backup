namespace Subscrify.Application.DependencyInjection;

public static class ServicesExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection _services)
    {
        _services.AddScoped<>();
        return _services;
    }
}
