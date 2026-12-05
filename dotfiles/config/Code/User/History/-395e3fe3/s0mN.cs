using Microsoft.Playwright;

namespace CareerOS.Infrastructure.Jobs.Interface;

public interface IJobCollector<T>
{
    public Task<T> CollectAsync(string url, Func<IPage, Task<T>> extract, CancellationToken cancellationToken = default) { }
}
