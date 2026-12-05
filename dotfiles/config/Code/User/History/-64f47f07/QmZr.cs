using CareerOS.Infrastructure.Jobs.Interface;

namespace CareerOS.Infrastructure.Jobs.Providers;

public class IndeedProvider(IJobCollector _collect)
{
    public async Task<string?> ListResult()
    {
        var page = await _collect.CollectAsync("https://br.indeed.com/");
        var title = page.Locator("h3");
        return await title.TextContentAsync();
    }
}
