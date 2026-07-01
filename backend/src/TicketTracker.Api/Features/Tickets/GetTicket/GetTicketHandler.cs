using Microsoft.EntityFrameworkCore;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;
using TicketTracker.Domain.Entities;

namespace TicketTracker.Api.Features.Tickets.GetTicket;

public sealed class GetTicketHandler(IAppDbContext dbContext)
{
    public async Task<Result<TicketResponse>> HandleAsync(Guid ticketId, CancellationToken cancellationToken)
    {
        TicketWithCreator? row = await dbContext.Tickets
            .Where(ticket => ticket.Id == ticketId)
            .Join(dbContext.Users, ticket => ticket.CreatedByUserId, user => user.Id, (ticket, user) => new TicketWithCreator(ticket, user.Email))
            .FirstOrDefaultAsync(cancellationToken);

        if (row is null)
        {
            return Result<TicketResponse>.Failure(AppError.NotFound("Ticket not found."));
        }

        return Result<TicketResponse>.Success(TicketMapper.ToResponse(row.Ticket, row.CreatorEmail));
    }

    private sealed record TicketWithCreator(Ticket Ticket, string CreatorEmail);
}
