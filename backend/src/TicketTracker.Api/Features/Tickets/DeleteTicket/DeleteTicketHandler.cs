using Microsoft.EntityFrameworkCore;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;
using TicketTracker.Domain.Entities;

namespace TicketTracker.Api.Features.Tickets.DeleteTicket;

public sealed class DeleteTicketHandler(IAppDbContext dbContext)
{
    public async Task<Result> HandleAsync(Guid ticketId, CancellationToken cancellationToken)
    {
        Ticket? ticket = await dbContext.Tickets.FirstOrDefaultAsync(candidate => candidate.Id == ticketId, cancellationToken);
        if (ticket is null)
        {
            return Result.Failure(AppError.NotFound("Ticket not found."));
        }

        dbContext.Tickets.Remove(ticket);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
