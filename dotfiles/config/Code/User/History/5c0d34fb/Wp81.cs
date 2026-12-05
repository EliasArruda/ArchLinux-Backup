using Xunit;
using FluentAssertions;
using SQLitePCL;
using System.Net;
using Server.src.Modules.Auth.Application.DTOs;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Server.src.Shared.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Xml;

namespace Testes.src.IntegrationTest;

public class AuthTest : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public AuthTest(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        factory.EnsureDatabaseIsCreated();
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_And_Login_ShouldSucceed()
    {
        AuthRequestDto dto = new(
            Email: "teste@finova.com",
            Password: "Test123",
            FirstName: "teste",
            LastName: "teste",
            Phone: "11 9 99999-9999",
            Job: "TI"
        );

        var registerResponse = await _client.PostAsJsonAsync("/api/auth/register", dto);

        // Status -> Ok
        registerResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var userExists = await db.Users.AnyAsync(u => u.Email == dto.Email);

            userExists.Should().BeTrue();
        }

        AuthLoginDto loginDto = new(
            Email: dto.Email,
            Password: dto.Password
        );

        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginDto);

        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var tokenResponse = await loginResponse.Content.ReadFromJsonAsync<TokenResponseDto>();
        tokenResponse.Should().NotBeNull();
        tokenResponse!.Token.Should().NotBeNullOrWhiteSpace();
    }
}