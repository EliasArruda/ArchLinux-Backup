using FocusFlow.Web.Features.Auth.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FocusFlow.Web.Infraestructure.Database.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<UserModel>
{
    private void PropertyConfiguration(EntityTypeBuilder<UserModel> builder)
    {
        builder.Property(x => x.Email)
            .IsRequired();
    }

    public void Configure(EntityTypeBuilder<UserModel> builder)
    {
        builder.ToTable("user_table");
        builder.HasKey(x => x.ID);
        PropertyConfiguration(builder);
    }
}
