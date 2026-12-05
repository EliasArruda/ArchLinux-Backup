using Xunit;
using FluentAssertions;
using SQLitePCL;

namespace Testes.src.IntegrationTest;

public class AuthTest : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthTest(CustomWebApplicationFactory factory)
    {
        factory.EnsureDatabaseIsCreated();
        _client = factory.CreateClient();
    }

    [Fact]

}