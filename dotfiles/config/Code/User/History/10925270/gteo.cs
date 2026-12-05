using CareerOS.Infrastructure.Jobs;
using CareerOS.Infrastructure.Jobs.Interface;

namespace CareerOS.Shared.Extensions;

public static class InjectionExtension
{
    public static IServiceCollection AddInjection(this IServiceCollection _service)
    {
        _service.AddScoped<IJobCollector, JobCollector>();
        _service.AddScoped<>();
        return _service;
    }
}
