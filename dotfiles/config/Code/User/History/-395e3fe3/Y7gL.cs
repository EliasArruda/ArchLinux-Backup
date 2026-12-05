using Microsoft.Playwright;

namespace CareerOS.Infrastructure.Jobs.Interface;

public interface IJobCollector
{
    public Task<?> CollectAsync(string url, Func<IPage, Task<?>> extract, CancellationToken cancellationToken = default) { }
}
