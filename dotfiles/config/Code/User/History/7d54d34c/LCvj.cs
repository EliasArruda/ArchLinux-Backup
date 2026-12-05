using Microsoft.Playwright;

namespace CareerOS.Infrastructure.Jobs;

public class JobCollector
{
    public async Task<string> CollectAsync(
        string url,
        CancellationToken cancellationToken = default
    )
    {
        using var playwright = await Playwright.CreateAsync();
    }
}
