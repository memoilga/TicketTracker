using Microsoft.EntityFrameworkCore;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;
using TicketTracker.Domain.Entities;

namespace TicketTracker.Api.Features.Epics.DeleteEpic;

public sealed class DeleteEpicHandler(IAppDbContext dbContext)
{
    public async Task<Result> HandleAsync(Guid epicId, CancellationToken cancellationToken)
    {
        Epic? epic = await dbContext.Epics
            .FirstOrDefaultAsync(candidate => candidate.Id == epicId, cancellationToken);
        if (epic is null)
        {
            return Result.Failure(AppError.NotFound("Epic not found."));
        }

        int ticketCount = await dbContext.Tickets.CountAsync(ticket => ticket.EpicId == epicId, cancellationToken);
        if (ticketCount > 0)
        {
            return Result.Failure(AppError.Conflict($"This epic is still referenced by {ticketCount} ticket(s) and cannot be deleted."));
        }

        dbContext.Epics.Remove(epic);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
