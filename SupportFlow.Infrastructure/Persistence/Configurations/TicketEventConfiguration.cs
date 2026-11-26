using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportFlow.Domain.Tickets;

namespace SupportFlow.Infrastructure.Persistence.Configurations;

internal sealed class TicketEventConfiguration : IEntityTypeConfiguration<TicketEvent>
{
    public void Configure(EntityTypeBuilder<TicketEvent> builder)
    {
        builder.ToTable("TicketEvents");

        builder.HasKey(e => e.Id)
            .IsClustered(false);

        // Indexes
        builder.HasIndex(
                e => new { e.TicketId, e.Revision },
                "UQ_TicketEvents_Ticket_Revision")
            .IsUnique()
            .IsClustered();

        // Properties
        builder.Property(e => e.Kind)
            .HasColumnName("KindCode");

        builder.Property(e => e.OccurredAtUtc)
            .HasPrecision(3)
            .HasDefaultValueSql(
                "(sysutcdatetime())",
                "DF_TicketEvents_Occurred");

        // Relationships
        builder.HasOne(te => te.Actor)
            .WithMany()
            .HasForeignKey(te => te.ActorId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_TicketEvents_Actor");

        builder.HasOne(te => te.AssigneeAfter)
            .WithMany()
            .HasForeignKey(te => te.AssigneeAfterId)
            .HasConstraintName("FK_TicketEvents_NewAgent");

        builder.HasOne(te => te.AssigneeBefore)
            .WithMany()
            .HasForeignKey(te => te.AssigneeBeforeId)
            .HasConstraintName("FK_TicketEvents_OldAgent");

        builder.HasOne(te => te.Ticket)
            .WithMany(t => t.TicketEvents)
            .HasForeignKey(te => te.TicketId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_TicketEvents_Ticket");
    }
}
