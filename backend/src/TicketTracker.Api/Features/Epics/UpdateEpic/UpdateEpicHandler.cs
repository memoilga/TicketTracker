using Microsoft.EntityFrameworkCore;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;
using TicketTracker.Domain.Entities;

namespace TicketTracker.Api.Features.Epics.UpdateEpic;

public sealed class UpdateEpicHandler(IAppDbContext dbContext, IClock clock)
{
    public async Task<Result<EpicResponse>> HandleAsync(Guid epicId, UpdateEpicRequest request, CancellationToken cancellationToken)
    {
        Epic? epic = await dbContext.Epics
            .FirstOrDefaultAsync(candidate => candidate.Id == epicId, cancellationToken);
        if (epic is null)
        {
            return Result<EpicResponse>.Failure(AppError.NotFound("Epic not found."));
        }

        epic.Update(request.Title, request.Description, clock.UtcNow);
        await dbContext.SaveChangesAsync(cancellationToken);

        int ticketCount = await dbContext.Tickets.CountAsync(ticket => ticket.EpicId == epicId, cancellationToken);

        return Result<EpicResponse>.Success(new EpicResponse(epic.Id, epic.TeamId, epic.Title, epic.Description, ticketCount, epic.CreatedAtUtc, epic.ModifiedAtUtc));
    }
}
