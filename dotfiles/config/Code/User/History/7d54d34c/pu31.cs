using Microsoft.Playwright;

namespace CareerOS.Infrastructure.Jobs;

public class JobCollector
{
    public async Task<string> CollectAsync(string url)
    {
        using var playwright = await Playwright.CreateAsync();

        await using var browser =
            await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });

        var page = await browser.NewPageAsync();

        await page.GotoAsync(
            url,
            new PageGotoOptions
            {
                WaitUntil = WaitUntilState.DOMContentLoaded,
                Timeout = 30_000
            });

        var html = await page.ContentAsync();

        return html;
    }
}
