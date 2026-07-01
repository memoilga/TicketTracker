using System.Collections.Concurrent;
using TicketTracker.Application.Abstractions;

namespace TicketTracker.IntegrationTests;

public sealed class CapturingEmailSender : IEmailSender
{
    private readonly ConcurrentDictionary<string, string> _verificationUrls = new(StringComparer.OrdinalIgnoreCase);

    public Task SendEmailVerificationAsync(string recipientEmail, string verificationUrl, CancellationToken cancellationToken)
    {
        _verificationUrls[recipientEmail] = verificationUrl;
        return Task.CompletedTask;
    }

    public string GetVerificationUrl(string recipientEmail)
    {
        if (_verificationUrls.TryGetValue(recipientEmail, out string? url))
        {
            return url;
        }

        throw new InvalidOperationException($"No verification email was captured for {recipientEmail}.");
    }
}
