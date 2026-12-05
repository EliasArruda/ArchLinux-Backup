using CareerOS.Infrastructure.Jobs.Interface;
using Microsoft.Playwright;
using Microsoft.VisualBasic;

namespace CareerOS.Infrastructure.Jobs;

public class JobCollector : IJobCollector
{
    public async Task<string> CollectAsync(
        string url,
        CancellationToken cancellationToken = default
    )
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser =
            await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = true,
                    ChromiumSandbox = true,
                    Args = new[]
                    {
                        "--disable-gpu"
                    }
                }
            );
        await using var context = await browser.NewContextAsync(new BrowserNewContextOptions
        {
            BypassCSP = false,
            IgnoreHTTPSErrors = false,
            AcceptDownloads = false,
            Geolocation = null,
            Permissions = new[] { "" },
            ExtraHTTPHeaders = new Dictionary<string, string>
            {
                {"DNT", "1"},
                {"Sec-Fetch-Site", "same-origin"}
            },
            StorageState = null
        });

        var page = await context.NewPageAsync();
        await page.GotoAsync(
            url,
            new PageGotoOptions
            {
                Timeout = 15_000,
                WaitUntil = WaitUntilState.DOMContentLoaded
            }
        );

        return await page.ContentAsync();
    }
}
