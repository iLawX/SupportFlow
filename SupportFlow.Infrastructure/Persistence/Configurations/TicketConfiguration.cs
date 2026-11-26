using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportFlow.Domain.Tickets;

namespace SupportFlow.Infrastructure.Persistence.Configurations;

internal sealed class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ToTable("Tickets");

        builder.HasKey(e => e.Id);

        // Indexes
        builder.HasIndex(
                e => new { e.AssigneeId, e.Id },
                "IX_Tickets_Assignee_Recent")
            .IsDescending(false, true)
            .HasFilter("([AssigneeId] IS NOT NULL)");

        builder.HasIndex(
                e => new { e.RequesterId, e.Id },
                "IX_Tickets_Requester_Recent")
            .IsDescending(false, true);

        builder.HasIndex(
                e => new { e.Status, e.Id },
                "IX_Tickets_Status_Recent")
            .IsDescending(false, true);

        // Properties
        builder.Property(e => e.Subject)
            .HasMaxLength(160)
            .IsRequired();

        builder.Property(e => e.Description)
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(e => e.Status)
            .HasColumnName("StatusCode")
            .HasDefaultValue(TicketStatus.Open, "DF_Tickets_Status")
            .HasSentinel(default);

        builder.Property(e => e.Priority)
            .HasColumnName("PriorityCode")
            .HasDefaultValue(TicketPriority.Normal, "DF_Tickets_Priority")
            .HasSentinel(default);

        builder.Property(e => e.CreatedAtUtc)
            .HasPrecision(3)
            .HasDefaultValueSql(
                "(sysutcdatetime())",
                "DF_Tickets_Created");

        builder.Property(e => e.UpdatedAtUtc)
            .HasPrecision(3)
            .HasDefaultValueSql(
                "(sysutcdatetime())",
                "DF_Tickets_Updated");

        builder.Property(e => e.ResolvedAtUtc)
            .HasPrecision(3);

        builder.Property(e => e.ClosedAtUtc)
            .HasPrecision(3);

        builder.Property(e => e.Revision)
            .HasDefaultValue(1, "DF_Tickets_Revision");

        builder.Property(e => e.Version)
            .IsRowVersion();

        // Relationships
        builder.HasOne(t => t.Assignee)
            .WithMany()
            .HasForeignKey(t => t.AssigneeId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Tickets_Assignee");

        builder.HasOne(t => t.Category)
            .WithMany()
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Tickets_Category");

        builder.HasOne(t => t.Requester)
            .WithMany()
            .HasForeignKey(t => t.RequesterId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Tickets_Requester");
    }
}