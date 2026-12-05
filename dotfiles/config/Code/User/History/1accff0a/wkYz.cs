using AuryNotes.Web.Features.Auth.Services;

namespace AuryNotes.Web.Extensions;

public static class DependencyInjectionExtension
{
    public static IServiceCollection AddInjection(this IServiceCollection _service)
    {
        _service.AddScoped<AuthService>();
        return _service;
    }
}
