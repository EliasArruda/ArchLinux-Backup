using FocusFlow.Web.Features.Auth.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FocusFlow.Web.Infraestructure.Database.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<UserModel>
{
    private void PropertyConfiguration(EntityTypeBuilder<UserModel> builder)
    {
        builder.Property(x => x.Username)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Email)
            .HasMaxLength(255)
            .HasColumnType("citext")
            .IsRequired();

        builder.Property(x => x.PasswordHash)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();
    }

    public void Configure(EntityTypeBuilder<UserModel> builder)
    {
        builder.ToTable("users");
        builder.HasKey(x => x.ID);
        builder.HasIndex(x => x.Email);
        builder.HasIndex(x => x.Username);
        PropertyConfiguration(builder);
    }
}
