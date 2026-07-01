using Microsoft.EntityFrameworkCore;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;
using TicketTracker.Domain.Entities;

namespace TicketTracker.Api.Features.Teams.DeleteTeam;

public sealed class DeleteTeamHandler(IAppDbContext dbContext)
{
    public async Task<Result> HandleAsync(Guid teamId, CancellationToken cancellationToken)
    {
        Team? team = await dbContext.Teams
            .FirstOrDefaultAsync(candidate => candidate.Id == teamId, cancellationToken);
        if (team is null)
        {
            return Result.Failure(AppError.NotFound("Team not found."));
        }

        int ticketCount = await dbContext.Tickets.CountAsync(ticket => ticket.TeamId == teamId, cancellationToken);
        int epicCount = await dbContext.Epics.CountAsync(epic => epic.TeamId == teamId, cancellationToken);
        if (ticketCount > 0 || epicCount > 0)
        {
            return Result.Failure(AppError.Conflict($"This team still has {ticketCount} ticket(s) and {epicCount} epic(s) and cannot be deleted."));
        }

        dbContext.Teams.Remove(team);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
