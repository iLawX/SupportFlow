using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportFlow.Domain.Accounts;

namespace SupportFlow.Infrastructure.Persistence.Configurations;

internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");

        builder.HasKey(e => e.Id);

        // Indexes
        builder.HasIndex(e => e.TokenHash, "UQ_RefreshTokens_Hash")
            .IsUnique();

        builder.HasIndex(
                e => new { e.UserId, e.Id },
                "UQ_RefreshTokens_UserToken")
            .IsUnique();

        builder.HasIndex(e => e.PreviousTokenId, "UX_RefreshTokens_Previous")
            .IsUnique()
            .HasFilter("([PreviousTokenId] IS NOT NULL)");

        // Properties
        builder.Property(e => e.ConsumedAtUtc)
            .HasPrecision(3)
            .IsConcurrencyToken();

        builder.Property(e => e.ExpiresAtUtc)
            .HasPrecision(3)
            .IsConcurrencyToken();

        builder.Property(e => e.IssuedAtUtc)
            .HasPrecision(3)
            .HasDefaultValueSql(
                "(sysutcdatetime())",
                "DF_RefreshTokens_Issued");

        builder.Property(e => e.RevokedAtUtc)
            .HasPrecision(3);

        builder.Property(e => e.TokenHash)
            .HasMaxLength(32);

        // Relationships
        builder.HasOne(rt => rt.User)
            .WithMany()
            .HasForeignKey(rt => rt.UserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_RefreshTokens_User");

        builder.HasOne<RefreshToken>()
            .WithOne()
            .HasPrincipalKey<RefreshToken>(rt => new { rt.UserId, rt.Id })
            .HasForeignKey<RefreshToken>(rt => new { rt.UserId, rt.PreviousTokenId })
            .HasConstraintName("FK_RefreshTokens_Previous");
    }
}