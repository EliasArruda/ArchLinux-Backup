using CareerOS.Infrastructure.Jobs;
using CareerOS.Infrastructure.Jobs.Interface;
using CareerOS.Infrastructure.Jobs.Providers;

namespace CareerOS.Shared.Extensions;

public static class InjectionExtension
{
    public static IServiceCollection AddInjection(this IServiceCollection _service)
    {
        _service.AddScoped<IJobCollector, JobCollector>();
        _service.AddScoped<IndeedProvider>();
        return _service;
    }
}
