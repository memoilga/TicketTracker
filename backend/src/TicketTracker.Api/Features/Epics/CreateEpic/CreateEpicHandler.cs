using Microsoft.EntityFrameworkCore;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;
using TicketTracker.Domain.Entities;

namespace TicketTracker.Api.Features.Epics.CreateEpic;

public sealed class CreateEpicHandler(IAppDbContext dbContext, IClock clock)
{
    public async Task<Result<EpicResponse>> HandleAsync(Guid teamId, CreateEpicRequest request, CancellationToken cancellationToken)
    {
        bool teamExists = await dbContext.Teams.AnyAsync(team => team.Id == teamId, cancellationToken);
        if (!teamExists)
        {
            return Result<EpicResponse>.Failure(AppError.NotFound("Team not found."));
        }

        Epic epic = Epic.Create(teamId, request.Title, request.Description, clock.UtcNow);
        dbContext.Epics.Add(epic);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result<EpicResponse>.Success(new EpicResponse(epic.Id, epic.TeamId, epic.Title, epic.Description, 0, epic.CreatedAtUtc, epic.ModifiedAtUtc));
    }
}
