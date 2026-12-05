using CareerOS.Infrastructure.Jobs;

namespace CareerOS.Shared.Extensions;

public static class InjectionExtension
{
    public static IServiceCollection AddInjection(this IServiceCollection _service)
    {
        _service.AddScoped<JobCollector>();
        return _service;
    }
}
