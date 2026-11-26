using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportFlow.Domain.Accounts;

namespace SupportFlow.Infrastructure.Persistence.Configurations;

internal sealed class UserConfigurations : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(e => e.Id);

        // Indexes
        builder.HasIndex(e => e.NormalizedEmail, "UQ_Users_NormalizedEmail")
            .IsUnique();

        // Properties
        builder.Property(e => e.CreatedAtUtc)
            .HasPrecision(3)
            .HasDefaultValueSql(
                "(sysutcdatetime())",
                "DF_Users_Created");

        builder.Property(e => e.DisplayName)
            .HasMaxLength(100);

        builder.Property(e => e.Email)
            .HasMaxLength(254);

        builder.Property(e => e.IsActive)
            .HasDefaultValue(true, "DF_Users_Active");

        builder.Property(e => e.NormalizedEmail)
            .HasMaxLength(254)
            .UseCollation("Latin1_General_100_BIN2");

        builder.Property(e => e.PasswordHash)
            .HasMaxLength(512);

        builder.Property(e => e.Role)
            .HasColumnName("RoleCode")
            .HasDefaultValue(UserRole.Requester, "DF_Users_Role")
            .HasSentinel(default);
    }
}