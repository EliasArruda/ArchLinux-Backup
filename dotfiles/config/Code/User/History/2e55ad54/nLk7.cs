using Npgsql.Replication;

namespace FocusFlow.Web.Extensions;

public static class AuryDbContextExtension
{
    public static IServiceCollection AuryDbExtension(this IServiceCollection _service, WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString("Postgres")
        return _service;
    }
}
