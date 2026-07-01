using Microsoft.EntityFrameworkCore;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Teams.GetTeam;

public sealed class GetTeamHandler(IAppDbContext dbContext)
{
    public async Task<Result<TeamResponse>> HandleAsync(Guid teamId, CancellationToken cancellationToken)
    {
        TeamResponse? team = await dbContext.Teams
            .Where(candidate => candidate.Id == teamId)
            .Select(candidate => new TeamResponse(
                candidate.Id,
                candidate.Name,
                dbContext.Tickets.Count(ticket => ticket.TeamId == candidate.Id),
                dbContext.Epics.Count(epic => epic.TeamId == candidate.Id),
                candidate.CreatedAtUtc,
                candidate.ModifiedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);

        if (team is null)
        {
            return Result<TeamResponse>.Failure(AppError.NotFound("Team not found."));
        }

        return Result<TeamResponse>.Success(team);
    }
}
