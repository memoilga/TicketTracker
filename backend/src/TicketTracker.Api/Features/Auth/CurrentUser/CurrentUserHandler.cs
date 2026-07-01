using Microsoft.EntityFrameworkCore;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;
using TicketTracker.Domain.Entities;

namespace TicketTracker.Api.Features.Auth.CurrentUser;

public sealed class CurrentUserHandler(IAppDbContext dbContext)
{
    public async Task<Result<AuthUserResponse>> HandleAsync(Guid userId, CancellationToken cancellationToken)
    {
        User? user = await dbContext.Users
            .FirstOrDefaultAsync(candidate => candidate.Id == userId, cancellationToken);

        if (user is null)
        {
            return Result<AuthUserResponse>.Failure(AppError.Unauthorized("The current session is no longer valid."));
        }

        return Result<AuthUserResponse>.Success(new AuthUserResponse(user.Id, user.Email, user.IsEmailVerified));
    }
}
