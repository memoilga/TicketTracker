using Microsoft.EntityFrameworkCore;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Epics.GetEpic;

public sealed class GetEpicHandler(IAppDbContext dbContext)
{
    public async Task<Result<EpicResponse>> HandleAsync(Guid epicId, CancellationToken cancellationToken)
    {
        EpicResponse? epic = await dbContext.Epics
            .Where(candidate => candidate.Id == epicId)
            .Select(candidate => new EpicResponse(
                candidate.Id,
                candidate.TeamId,
                candidate.Title,
                candidate.Description,
                dbContext.Tickets.Count(ticket => ticket.EpicId == candidate.Id),
                candidate.CreatedAtUtc,
                candidate.ModifiedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);

        if (epic is null)
        {
            return Result<EpicResponse>.Failure(AppError.NotFound("Epic not found."));
        }

        return Result<EpicResponse>.Success(epic);
    }
}
