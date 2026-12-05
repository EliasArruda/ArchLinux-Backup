using Microsoft.AspNetCore.Mvc.Routing;

namespace CareerOS.Infrastructure.Jobs;

public class JobCollector(HttpClient _client)
{
    public Task<string> CollectorAsync(string url)
}
