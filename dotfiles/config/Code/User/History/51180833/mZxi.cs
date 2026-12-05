using BcryptHash = BCrypt.Net.BCrypt;
using AuryNotes.Web.Features.Auth.Models;
using AuryNotes.Web.Infraestructure.Database;
using Microsoft.EntityFrameworkCore;

namespace AuryNotes.Web.Features.Auth.Services;

public class AuthService(IDbContextFactory<AuryDbContext> contextFactory)
{
    public async Task CreateUserAsync(DTOs.UserRequestDto dto, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var hashPassword = BcryptHash.HashPassword(dto.Password);
        User user = new()
        {
            Email = dto.Email,
            Username = dto.Username,
            PasswordHash = hashPassword
        };
        await db.Users.AddAsync(user);
        await db.SaveChangesAsync();
    }
}
