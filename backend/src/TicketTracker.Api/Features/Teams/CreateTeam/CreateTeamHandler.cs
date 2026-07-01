using Microsoft.EntityFrameworkCore;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;
using TicketTracker.Domain.Entities;

namespace TicketTracker.Api.Features.Teams.CreateTeam;

public sealed class CreateTeamHandler(IAppDbContext dbContext, IClock clock)
{
    public async Task<Result<TeamResponse>> HandleAsync(CreateTeamRequest request, CancellationToken cancellationToken)
    {
        string normalizedName = Team.NormalizeName(request.Name);
        bool nameTaken = await dbContext.Teams
            .AnyAsync(team => team.NameNormalized == normalizedName, cancellationToken);
        if (nameTaken)
        {
            return Result<TeamResponse>.Failure(AppError.Conflict("A team with this name already exists."));
        }

        Team team = Team.Create(request.Name, clock.UtcNow);
        dbContext.Teams.Add(team);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result<TeamResponse>.Success(new TeamResponse(team.Id, team.Name, 0, 0, team.CreatedAtUtc, team.ModifiedAtUtc));
    }
}
