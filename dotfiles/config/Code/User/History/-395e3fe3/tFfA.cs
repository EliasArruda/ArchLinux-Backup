using Microsoft.Playwright;

namespace CareerOS.Infrastructure.Jobs.Interface;

public interface IJobCollector
{
    public Task<T> CollectAsync<T>(
        string url,
        Func<IPage, Task<T>> extract,
        CancellationToken cancellationToken = default
    );
}
