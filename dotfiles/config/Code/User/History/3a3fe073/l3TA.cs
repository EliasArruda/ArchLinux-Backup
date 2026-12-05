using FocusFlow.Web.Infraestructure.Database;
using Microsoft.EntityFrameworkCore;

namespace FocusFlow.Web.Features.Auth.Services;

public class AuthService(IDbContextFactory<AuryDbContext> _context)
{
    public async Task CreateUser(DTOs.UserRequestDTO dto, CancellationToken cancellationToken = default) { }
}
