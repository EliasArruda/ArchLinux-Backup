using FocusFlow.Web.Features.Auth.Models;
using Microsoft.EntityFrameworkCore;

namespace FocusFlow.Web.Infraestructure.Database;

public class AuryDbContext(DbContextOptions<AuryDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AuryDbContext).Assembly);
    }

}
