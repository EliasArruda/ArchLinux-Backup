namespace CareerOS.Infrastructure.Jobs;

public class JobCollector(HttpClient _client)
{
    public async Task<string> CollectAsync(string url)
    {
        return await _client.GetStringAsync(url);
    }
}
