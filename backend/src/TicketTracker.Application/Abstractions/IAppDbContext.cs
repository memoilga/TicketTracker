using Microsoft.EntityFrameworkCore;
using TicketTracker.Domain.Entities;

namespace TicketTracker.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<User> Users { get; }

    DbSet<EmailVerificationToken> EmailVerificationTokens { get; }

    DbSet<Team> Teams { get; }

    DbSet<Epic> Epics { get; }

    DbSet<Ticket> Tickets { get; }

    DbSet<Comment> Comments { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
