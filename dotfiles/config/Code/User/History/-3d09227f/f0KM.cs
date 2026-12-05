using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Subscrify.Infrastructure.Identity.Auth;

namespace Subscrify.Infrastructure.Data.Configurations.Auth;

public class AuthConfigurationUser : IEntityTypeConfiguration<ApplicationUser>
{
    public static void ConfigureIndex(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.HasIndex(e => e.Email).IsUnique();
    }

    public static void ConfigureProperty(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(f => f.FirstName).IsRequired();
        builder.Property(c => c.CreatedAt).IsRequired();
        builder.Property(u => u.UpdatedAt).IsRequired();
    }

    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        ConfigureIndex(builder);
        ConfigureProperty(builder);
    }
}
