using Microsoft.AspNetCore.Mvc.Routing;

namespace CareerOS.Infrastructure.Jobs;

public class ExtractJob(HttpClient _client)
{
    public async Task<string> ExtractAsync(string url)
    {
        return await _client.GetStringAsync(url);
    }
}
