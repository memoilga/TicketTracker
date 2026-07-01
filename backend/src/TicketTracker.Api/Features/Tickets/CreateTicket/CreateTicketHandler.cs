using Microsoft.EntityFrameworkCore;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;
using TicketTracker.Domain.Entities;
using TicketTracker.Domain.Enums;

namespace TicketTracker.Api.Features.Tickets.CreateTicket;

public sealed class CreateTicketHandler(IAppDbContext dbContext, IClock clock)
{
    public async Task<Result<TicketResponse>> HandleAsync(Guid teamId, CreateTicketRequest request, Guid userId, CancellationToken cancellationToken)
    {
        if (!TicketTypes.TryParse(request.Type, out TicketType type))
        {
            return Result<TicketResponse>.Failure(AppError.Validation("Type must be one of: bug, feature, fix."));
        }

        bool teamExists = await dbContext.Teams.AnyAsync(team => team.Id == teamId, cancellationToken);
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

            if (!Ticket.IsEpicTeamConsistent(teamId, epic.TeamId))
            {
                return Result<TicketResponse>.Failure(AppError.Validation("The selected epic does not belong to the selected team."));
            }
        }

        User? creator = await dbContext.Users.FirstOrDefaultAsync(user => user.Id == userId, cancellationToken);
        if (creator is null)
        {
            return Result<TicketResponse>.Failure(AppError.Unauthorized("The current session is no longer valid."));
        }

        Ticket ticket = Ticket.Create(teamId, request.EpicId, type, request.Title, request.Body, userId, clock.UtcNow);
        dbContext.Tickets.Add(ticket);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result<TicketResponse>.Success(TicketMapper.ToResponse(ticket, creator.Email));
    }
}
