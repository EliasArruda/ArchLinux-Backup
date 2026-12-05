using CareerOS.Infrastructure.Jobs.Interface;

namespace CareerOS.Infrastructure.Jobs.Providers;

public class IndeedProvider(IJobCollector _collect)
{
    public Task<string> ListResult() { }
}
