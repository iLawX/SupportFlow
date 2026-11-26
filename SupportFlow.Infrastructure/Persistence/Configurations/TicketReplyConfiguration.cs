using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportFlow.Domain.Tickets;

namespace SupportFlow.Infrastructure.Persistence.Configurations;

internal sealed class TicketReplyConfiguration : IEntityTypeConfiguration<TicketReply>
{
    public void Configure(EntityTypeBuilder<TicketReply> builder)
    {
        builder.ToTable("TicketReplies");

        builder.HasKey(e => e.Id)
            .IsClustered(false);

        // Indexes
        builder.HasIndex(
                e => new { e.TicketId, e.Revision },
                "UQ_TicketReplies_Ticket_Revision")
            .IsUnique()
            .IsClustered();

        // Properties
        builder.Property(e => e.Body)
            .HasMaxLength(2000);

        builder.Property(e => e.CreatedAtUtc)
            .HasPrecision(3)
            .HasDefaultValueSql(
                "(sysutcdatetime())",
                "DF_TicketReplies_Created");

        // Relationships
        builder.HasOne(tr => tr.Author)
            .WithMany()
            .HasForeignKey(tr => tr.AuthorId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_TicketReplies_Author");

        builder.HasOne(tr => tr.Ticket)
            .WithMany(t => t.TicketReplies)
            .HasForeignKey(tr => tr.TicketId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_TicketReplies_Ticket");
    }
}