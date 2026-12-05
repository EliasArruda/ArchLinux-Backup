using Npgsql.Replication;

namespace FocusFlow.Web.Extensions;

public static class AuryDbContextExtension
{
    public static IServiceCollection AuryDbExtension(this IServiceCollection _service)
    {
        return _service;
    }
}
