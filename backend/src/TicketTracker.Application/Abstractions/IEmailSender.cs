namespace TicketTracker.Application.Abstractions;

public interface IEmailSender
{
    Task SendEmailVerificationAsync(string recipientEmail, string verificationUrl, CancellationToken cancellationToken);
}
