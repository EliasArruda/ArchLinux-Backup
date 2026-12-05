using FocusFlow.Web.Features.Auth.Models;
using FocusFlow.Web.Infraestructure.Database;
using Microsoft.EntityFrameworkCore;

namespace FocusFlow.Web.Features.Auth.Services;

public class AuthService(IDbContextFactory<AuryDbContext> contextFactory)
{
    public async Task CreateUserAsync(DTOs.UserRequestDTO dto, CancellationToken cancellationToken = default)
    {
        await using var db = await _context.CreateDbContextAsync(cancellationToken);
        User user = new()
        {
            Email = dto.Email,
            Username = dto.Username,
        };
    }
}
