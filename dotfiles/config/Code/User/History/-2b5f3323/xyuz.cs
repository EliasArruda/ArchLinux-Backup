using Microsoft.Extensions.DependencyInjection;

namespace VeyraScreen.Shared.Extensions;

public static class InjectionExtension
{
    public static IServiceCollection AddInjectionExtension(this IServiceCollection _service)
    {
        _service.AddSingleton<>();
        return _service;
    }
}
