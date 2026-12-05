using FocusFlow.Web.Infraestructure.Database;
using Microsoft.EntityFrameworkCore;
using Npgsql.Replication;

namespace FocusFlow.Web.Extensions;

public static class AuryDbContextExtension
{
    public static IServiceCollection AuryDbExtension(this IServiceCollection _service, WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException(
                "A 'Postgres' connection string has not been configured."
            );

        builder.Services.AddPooledDbContextFactory<AuryDbContext>(options =>
            options.UseNpgsql(connectionString));

        return _service;
    }
}
