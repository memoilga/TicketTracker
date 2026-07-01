namespace TicketTracker.Api.Infrastructure;

public sealed class EmailVerificationOptions
{
    public const string SectionName = "EmailVerification";

    public string FrontendBaseUrl { get; set; } = string.Empty;
}
