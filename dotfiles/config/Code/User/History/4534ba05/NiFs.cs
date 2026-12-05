using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TesteAprende.Model;

namespace TesteAprende.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>()
          .HasIndex(u => u.CPF)
          .IsUnique()
          .HasFilter("[CPF] IS NOT NULL"); // índice parcial: ignora NULLs

        // Configurar tamanho máximo de campos (evita colunas NVARCHAR(MAX))
        builder.Entity<ApplicationUser>()
            .Property(u => u.NomeCompleto)
            .HasMaxLength(150);

        builder.Entity<ApplicationUser>()
            .Property(u => u.CPF)
            .HasMaxLength(14); // "000.000.000-00"
    }
}