using Microsoft.EntityFrameworkCore;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;
using TicketTracker.Domain.Entities;

namespace TicketTracker.Api.Features.Auth.Login;

public sealed class LoginHandler(IAppDbContext dbContext, IPasswordHasher passwordHasher)
{
    private const string EmailNotVerifiedCode = "EMAIL_NOT_VERIFIED";

    public async Task<Result<AuthUserResponse>> HandleAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        string normalizedEmail = User.NormalizeEmail(request.Email);
        User? user = await dbContext.Users
            .FirstOrDefaultAsync(candidate => candidate.EmailNormalized == normalizedEmail, cancellationToken);

        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Result<AuthUserResponse>.Failure(AppError.Unauthorized("Invalid email or password."));
        }

        if (!user.IsEmailVerified)
        {
            return Result<AuthUserResponse>.Failure(AppError.Forbidden("Your account is not verified yet.", EmailNotVerifiedCode));
        }

        return Result<AuthUserResponse>.Success(new AuthUserResponse(user.Id, user.Email, user.IsEmailVerified));
    }
}
