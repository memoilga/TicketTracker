using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using TicketTracker.Application.Abstractions;

namespace TicketTracker.Infrastructure.Email;

public sealed class SmtpEmailSender(IOptions<SmtpOptions> options) : IEmailSender
{
    private const int ImplicitTlsPort = 465;

    public async Task SendEmailVerificationAsync(string recipientEmail, string verificationUrl, CancellationToken cancellationToken)
    {
        SmtpOptions settings = options.Value;
        MimeMessage message = BuildMessage(settings.FromAddress, recipientEmail, verificationUrl);

        using var client = new SmtpClient();
        await client.ConnectAsync(settings.Host, settings.Port, ResolveSecureSocketOptions(settings), cancellationToken);

        if (!string.IsNullOrEmpty(settings.Username))
        {
            await client.AuthenticateAsync(settings.Username, settings.Password, cancellationToken);
        }

        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }

    private static MimeMessage BuildMessage(string fromAddress, string recipientEmail, string verificationUrl)
    {
        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(fromAddress));
        message.To.Add(MailboxAddress.Parse(recipientEmail));
        message.Subject = "Verify your email address";

        var bodyBuilder = new BodyBuilder
        {
            TextBody = $"Confirm your email address by opening the following link:\n\n{verificationUrl}\n\nThis link expires in 24 hours.",
            HtmlBody = $"<p>Confirm your email address by opening the following link:</p><p><a href=\"{verificationUrl}\">{verificationUrl}</a></p><p>This link expires in 24 hours.</p>"
        };
        message.Body = bodyBuilder.ToMessageBody();

        return message;
    }

    private static SecureSocketOptions ResolveSecureSocketOptions(SmtpOptions settings)
    {
        if (settings.Port == ImplicitTlsPort)
        {
            return SecureSocketOptions.SslOnConnect;
        }

        if (!string.IsNullOrEmpty(settings.Username))
        {
            return SecureSocketOptions.StartTls;
        }

        return SecureSocketOptions.StartTlsWhenAvailable;
    }
}
