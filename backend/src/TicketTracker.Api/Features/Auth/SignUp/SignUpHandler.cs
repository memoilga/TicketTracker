using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;
using TicketTracker.Domain.Entities;

namespace TicketTracker.Api.Features.Auth.SignUp;

public sealed class SignUpHandler(
    IAppDbContext dbContext,
    IPasswordHasher passwordHasher,
    IEmailSender emailSender,
    IClock clock,
    IOptions<EmailVerificationOptions> emailVerificationOptions)
{
    public async Task<Result> HandleAsync(SignUpRequest request, CancellationToken cancellationToken)
    {
        string normalizedEmail = User.NormalizeEmail(request.Email);
        bool emailAlreadyUsed = await dbContext.Users
            .AnyAsync(user => user.EmailNormalized == normalizedEmail, cancellationToken);
        if (emailAlreadyUsed)
        {
            return Result.Failure(AppError.Conflict("An account with this email already exists."));
        }

        DateTimeOffset now = clock.UtcNow;
        string passwordHash = passwordHasher.Hash(request.Password);
        User user = User.Create(request.Email, passwordHash, now);

        string rawToken = VerificationTokens.CreateRawToken();
        EmailVerificationToken token = EmailVerificationToken.Issue(user.Id, VerificationTokens.Hash(rawToken), now);

        dbContext.Users.Add(user);
        dbContext.EmailVerificationTokens.Add(token);
        await dbContext.SaveChangesAsync(cancellationToken);

        string verificationUrl = VerificationTokens.BuildVerificationUrl(emailVerificationOptions.Value.FrontendBaseUrl, rawToken);
        await emailSender.SendEmailVerificationAsync(user.Email, verificationUrl, cancellationToken);

        return Result.Success();
    }
}
