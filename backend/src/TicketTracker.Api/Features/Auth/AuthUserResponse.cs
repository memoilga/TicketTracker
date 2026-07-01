namespace TicketTracker.Api.Features.Auth;

public sealed record AuthUserResponse(Guid Id, string Email, bool IsEmailVerified);
