using Microsoft.EntityFrameworkCore;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;
using TicketTracker.Domain.Entities;

namespace TicketTracker.Api.Features.Auth.VerifyEmail;

public sealed class VerifyEmailHandler(IAppDbContext dbContext, IClock clock)
{
    public async Task<Result> HandleAsync(VerifyEmailRequest request, CancellationToken cancellationToken)
    {
        string tokenHash = VerificationTokens.Hash(request.Token);
        EmailVerificationToken? token = await dbContext.EmailVerificationTokens
            .FirstOrDefaultAsync(candidate => candidate.TokenHash == tokenHash, cancellationToken);

        if (token is null)
        {
            return Result.Failure(AppError.NotFound("The verification token is not valid."));
        }

        if (token.IsConsumed)
        {
            return Result.Failure(AppError.Conflict("The verification token has already been used."));
        }

        DateTimeOffset now = clock.UtcNow;
        if (token.IsExpired(now))
        {
            return Result.Failure(AppError.Gone("The verification token has expired."));
        }

        User? user = await dbContext.Users
            .FirstOrDefaultAsync(candidate => candidate.Id == token.UserId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(AppError.NotFound("The verification token is not valid."));
        }

        token.Consume(now);
        user.MarkEmailVerified(now);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
