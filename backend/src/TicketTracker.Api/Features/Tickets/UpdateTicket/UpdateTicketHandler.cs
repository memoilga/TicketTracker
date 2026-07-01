using Microsoft.EntityFrameworkCore;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;
using TicketTracker.Domain.Entities;
using TicketTracker.Domain.Enums;

namespace TicketTracker.Api.Features.Tickets.UpdateTicket;

public sealed class UpdateTicketHandler(IAppDbContext dbContext, IClock clock)
{
    public async Task<Result<TicketResponse>> HandleAsync(Guid ticketId, UpdateTicketRequest request, CancellationToken cancellationToken)
    {
        if (!TicketTypes.TryParse(request.Type, out TicketType type))
        {
            return Result<TicketResponse>.Failure(AppError.Validation("Type must be one of: bug, feature, fix."));
        }

        if (!TicketStates.TryParse(request.State, out TicketState state))
        {
            return Result<TicketResponse>.Failure(AppError.Validation("State must be one of the canonical ticket states."));
        }

        Ticket? ticket = await dbContext.Tickets.FirstOrDefaultAsync(candidate => candidate.Id == ticketId, cancellationToken);
        if (ticket is null)
        {
            return Result<TicketResponse>.Failure(AppError.NotFound("Ticket not found."));
        }

        bool teamExists = await dbContext.Teams.AnyAsync(team => team.Id == request.TeamId, cancellationToken);
        if (!teamExists)
        {
            return Result<TicketResponse>.Failure(AppError.NotFound("Team not found."));
        }

        if (request.EpicId is Guid epicId)
        {
            Epic? epic = await dbContext.Epics.FirstOrDefaultAsync(candidate => candidate.Id == epicId, cancellationToken);
            if (epic is null)
            {
                return Result<TicketResponse>.Failure(AppError.NotFound("Epic not found."));
            }

            if (!Ticket.IsEpicTeamConsistent(request.TeamId, epic.TeamId))
            {
                return Result<TicketResponse>.Failure(AppError.Validation("The selected epic does not belong to the selected team."));
            }
        }

        ticket.Update(request.TeamId, request.EpicId, type, state, request.Title, request.Body, clock.UtcNow);
        await dbContext.SaveChangesAsync(cancellationToken);

        string creatorEmail = await dbContext.Users
            .Where(user => user.Id == ticket.CreatedByUserId)
            .Select(user => user.Email)
            .FirstAsync(cancellationToken);

        return Result<TicketResponse>.Success(TicketMapper.ToResponse(ticket, creatorEmail));
    }
}
