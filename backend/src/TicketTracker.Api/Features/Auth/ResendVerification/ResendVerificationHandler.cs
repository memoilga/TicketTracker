using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;
using TicketTracker.Domain.Entities;

namespace TicketTracker.Api.Features.Auth.ResendVerification;

public sealed class ResendVerificationHandler(
    IAppDbContext dbContext,
    IEmailSender emailSender,
    IClock clock,
    IOptions<EmailVerificationOptions> emailVerificationOptions)
{
    public async Task<Result> HandleAsync(ResendVerificationRequest request, CancellationToken cancellationToken)
    {
        string normalizedEmail = User.NormalizeEmail(request.Email);
        User? user = await dbContext.Users
            .FirstOrDefaultAsync(candidate => candidate.EmailNormalized == normalizedEmail, cancellationToken);

        if (user is null || user.IsEmailVerified)
        {
            return Result.Success();
        }

        DateTimeOffset now = clock.UtcNow;
        List<EmailVerificationToken> activeTokens = await dbContext.EmailVerificationTokens
            .Where(token => token.UserId == user.Id && token.ConsumedAtUtc == null)
            .ToListAsync(cancellationToken);
        foreach (EmailVerificationToken activeToken in activeTokens)
        {
            activeToken.Consume(now);
        }

        string rawToken = VerificationTokens.CreateRawToken();
        EmailVerificationToken newToken = EmailVerificationToken.Issue(user.Id, VerificationTokens.Hash(rawToken), now);
        dbContext.EmailVerificationTokens.Add(newToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        string verificationUrl = VerificationTokens.BuildVerificationUrl(emailVerificationOptions.Value.FrontendBaseUrl, rawToken);
        await emailSender.SendEmailVerificationAsync(user.Email, verificationUrl, cancellationToken);

        return Result.Success();
    }
}
