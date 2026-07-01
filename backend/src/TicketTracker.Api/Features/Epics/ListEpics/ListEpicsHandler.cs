using Microsoft.EntityFrameworkCore;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Epics.ListEpics;

public sealed class ListEpicsHandler(IAppDbContext dbContext)
{
    public async Task<Result<List<EpicResponse>>> HandleAsync(Guid teamId, CancellationToken cancellationToken)
    {
        bool teamExists = await dbContext.Teams.AnyAsync(team => team.Id == teamId, cancellationToken);
        if (!teamExists)
        {
            return Result<List<EpicResponse>>.Failure(AppError.NotFound("Team not found."));
        }

        List<EpicResponse> epics = await dbContext.Epics
            .Where(epic => epic.TeamId == teamId)
            .OrderBy(epic => epic.Title)
            .Select(epic => new EpicResponse(
                epic.Id,
                epic.TeamId,
                epic.Title,
                epic.Description,
                dbContext.Tickets.Count(ticket => ticket.EpicId == epic.Id),
                epic.CreatedAtUtc,
                epic.ModifiedAtUtc))
            .ToListAsync(cancellationToken);

        return Result<List<EpicResponse>>.Success(epics);
    }
}
