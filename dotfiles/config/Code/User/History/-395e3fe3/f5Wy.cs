using Microsoft.Playwright;

namespace CareerOS.Infrastructure.Jobs.Interface;

public interface IJobCollector
{
    public Task<IPage> CollectAsync(string url, CancellationToken cancellationToken = default);
}
