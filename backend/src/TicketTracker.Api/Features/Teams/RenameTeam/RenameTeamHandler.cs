using Microsoft.EntityFrameworkCore;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;
using TicketTracker.Domain.Entities;

namespace TicketTracker.Api.Features.Teams.RenameTeam;

public sealed class RenameTeamHandler(IAppDbContext dbContext, IClock clock)
{
    public async Task<Result<TeamResponse>> HandleAsync(Guid teamId, RenameTeamRequest request, CancellationToken cancellationToken)
    {
        Team? team = await dbContext.Teams
            .FirstOrDefaultAsync(candidate => candidate.Id == teamId, cancellationToken);
        if (team is null)
        {
            return Result<TeamResponse>.Failure(AppError.NotFound("Team not found."));
        }

        string normalizedName = Team.NormalizeName(request.Name);
        bool nameTaken = await dbContext.Teams
            .AnyAsync(candidate => candidate.Id != teamId && candidate.NameNormalized == normalizedName, cancellationToken);
        if (nameTaken)
        {
            return Result<TeamResponse>.Failure(AppError.Conflict("A team with this name already exists."));
        }

        team.Rename(request.Name, clock.UtcNow);
        await dbContext.SaveChangesAsync(cancellationToken);

        int ticketCount = await dbContext.Tickets.CountAsync(ticket => ticket.TeamId == teamId, cancellationToken);
        int epicCount = await dbContext.Epics.CountAsync(epic => epic.TeamId == teamId, cancellationToken);

        return Result<TeamResponse>.Success(new TeamResponse(team.Id, team.Name, ticketCount, epicCount, team.CreatedAtUtc, team.ModifiedAtUtc));
    }
}
