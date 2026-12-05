using Flowly.Infrastructure.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Flowly.Infrastructure.Extensions;

public static class EntityExtension
{
    public static IServiceCollection AddEntityExtension(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = _config.GetConnectionString("Default")
            ?? throw new InvalidOperationException(
                "ConnectionString 'Default' NotFound"
            );

        _service.AddDbContext<AppDbContext>(
            options => options.UseNpgsql(connectionString));

        _service
            .AddIdentity<ApplicationUser, IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        return _service;
    }
}
