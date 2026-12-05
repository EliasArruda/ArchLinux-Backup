using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Subscrify.Infrastructure.Identity.Auth;

namespace Subscrify.Infrastructure.Data.Configurations.Auth;

public class AuthConfigurationRole : IEntityTypeConfiguration<ApplicationRole>
{
    public void Configure(EntityTypeBuilder<ApplicationRole> builder)
    {
        builder.HasIndex(i => i.Id).IsUnique();
    }
}