using CareerOS.Infrastructure.Jobs.Interface;

namespace CareerOS.Infrastructure.Jobs.Providers;

public class IndeedProvider(IJobCollector _collect)
{
    public async Task<string?> ListResult()
    {
        var page = await _collect.CollectAsync(
            "https://br.indeed.com/",
            async page =>
            {
                return await page.Locator("h3").TextContentAsync();
            }
        );
        return page;
    }
}
