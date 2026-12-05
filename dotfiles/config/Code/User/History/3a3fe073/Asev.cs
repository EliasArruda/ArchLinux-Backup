using BCrypt.Net;
using FocusFlow.Web.Features.Auth.Models;
using FocusFlow.Web.Infraestructure.Database;
using Microsoft.EntityFrameworkCore;

namespace FocusFlow.Web.Features.Auth.Services;

public class AuthService(IDbContextFactory<AuryDbContext> contextFactory)
{
    public async Task CreateUserAsync(DTOs.UserRequestDto dto, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var hashPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        User user = new()
        {
            Email = dto.Email,
            Username = dto.Username,
            PasswordHash = hashPassword
        };
    }
}
