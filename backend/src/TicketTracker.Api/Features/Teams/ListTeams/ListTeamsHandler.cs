using Microsoft.EntityFrameworkCore;
using TicketTracker.Application.Abstractions;

namespace TicketTracker.Api.Features.Teams.ListTeams;

public sealed class ListTeamsHandler(IAppDbContext dbContext)
{
    public async Task<List<TeamResponse>> HandleAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Teams
            .OrderBy(team => team.Name)
            .Select(team => new TeamResponse(
                team.Id,
                team.Name,
                dbContext.Tickets.Count(ticket => ticket.TeamId == team.Id),
                dbContext.Epics.Count(epic => epic.TeamId == team.Id),
                team.CreatedAtUtc,
                team.ModifiedAtUtc))
            .ToListAsync(cancellationToken);
    }
}
