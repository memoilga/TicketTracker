using Microsoft.EntityFrameworkCore;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;
using TicketTracker.Domain.Entities;
using TicketTracker.Domain.Enums;

namespace TicketTracker.Api.Features.Tickets.UpdateTicketState;

public sealed class UpdateTicketStateHandler(IAppDbContext dbContext, IClock clock)
{
    public async Task<Result<TicketResponse>> HandleAsync(Guid ticketId, UpdateTicketStateRequest request, CancellationToken cancellationToken)
    {
        if (!TicketStates.TryParse(request.State, out TicketState state))
        {
            return Result<TicketResponse>.Failure(AppError.Validation("State must be one of the canonical ticket states."));
        }

        Ticket? ticket = await dbContext.Tickets.FirstOrDefaultAsync(candidate => candidate.Id == ticketId, cancellationToken);
        if (ticket is null)
        {
            return Result<TicketResponse>.Failure(AppError.NotFound("Ticket not found."));
        }

        ticket.ChangeState(state, clock.UtcNow);
        await dbContext.SaveChangesAsync(cancellationToken);

        string creatorEmail = await dbContext.Users
            .Where(user => user.Id == ticket.CreatedByUserId)
            .Select(user => user.Email)
            .FirstAsync(cancellationToken);

        return Result<TicketResponse>.Success(TicketMapper.ToResponse(ticket, creatorEmail));
    }
}
