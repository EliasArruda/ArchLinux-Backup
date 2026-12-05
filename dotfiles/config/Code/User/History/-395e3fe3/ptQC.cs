namespace CareerOS.Infrastructure.Jobs.Interface;

public interface IJobCollector
{
    public Task<string> CollectAsync(string url, CancellationToken cancellationToken = default);
}
