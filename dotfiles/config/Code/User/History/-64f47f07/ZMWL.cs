using CareerOS.Infrastructure.Jobs.Interface;

namespace CareerOS.Infrastructure.Jobs.Providers;

public class IndeedProvider(IJobCollector _collect)
{
    public async Task<string> ListResult()
    {
        var response = await _collect.CollectAsync("https://br.indeed.com/");
    }
}
