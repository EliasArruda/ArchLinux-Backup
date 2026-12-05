using Microsoft.AspNetCore.Mvc.Routing;

namespace CareerOS.Infrastructure.Jobs;

public class JobCollector(HttpClient _client)
{
    public async Task<string> CollectorAsync(string url)
    {
        return await _client.GetStringAsync(url);
    }
}
