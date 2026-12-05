using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Flowly.Shared.Extensions;

public static class EntityExtension
{
    public static IServiceCollection AddEntityExtension(this IServiceCollection _service, IConfiguration _config)
    {
        var connectionString = _config.GetConnectionString("Default")
            ?? throw new InvalidOperationException(
                "ConnectionString 'Default' NotFound"
            );

        _service.AddDb
        return _service;
    }
}
