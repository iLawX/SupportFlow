using Microsoft.EntityFrameworkCore;
using SupportFlow.Domain.Accounts;
using SupportFlow.Domain.Categories;
using SupportFlow.Domain.Tickets;

namespace SupportFlow.Application.Common.Abstractions.Data;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<Category> Categories { get; }
    DbSet<Ticket> Tickets { get; }
    DbSet<TicketEvent> TicketEvents { get; }
    DbSet<TicketReply> TicketReplies { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
