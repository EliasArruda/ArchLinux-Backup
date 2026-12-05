using CareerOS.Infrastructure.Jobs.Interface;
using Microsoft.Playwright;

namespace CareerOS.Infrastructure.Jobs;

public class JobCollector : IJobCollector
{
    public async Task<T> CollectAsync<T>(
        string url,
        Func<IPage, Task<T>> extract,
        CancellationToken cancellationToken = default
    )
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser =
            await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Channel = "chrome",
                    Headless = false,
                }
            );
        await using var context = await browser.NewContextAsync(new BrowserNewContextOptions
        {

        });

        var page = await context.NewPageAsync();
        await page.GotoAsync(
            url,
            new PageGotoOptions
            {
                Timeout = 30_000,
                WaitUntil = WaitUntilState.DOMContentLoaded
            }
        );

        return await extract(page);
    }
}
