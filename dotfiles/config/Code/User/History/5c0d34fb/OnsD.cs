using Xunit;
using FluentAssertions;

namespace Testes.src.IntegrationTest;

public class AuthTest : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthTest(CustomWebApplicationFactory factory)
}