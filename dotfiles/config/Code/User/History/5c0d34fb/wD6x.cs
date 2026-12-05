using Xunit;
using FluentAssertions;
using SQLitePCL;
using System.Net;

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
    public async Task Teste_Exemplo()
    {
        var response = await _client.GetAsync("/api/auth/teste");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}