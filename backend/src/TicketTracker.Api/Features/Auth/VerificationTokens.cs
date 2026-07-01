using System.Security.Cryptography;
using System.Text;

namespace TicketTracker.Api.Features.Auth;

public static class VerificationTokens
{
    private const int TokenByteLength = 32;

    public static string CreateRawToken()
    {
        byte[] bytes = RandomNumberGenerator.GetBytes(TokenByteLength);
        return Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_').TrimEnd('=');
    }

    public static string Hash(string rawToken)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(rawToken));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public static string BuildVerificationUrl(string frontendBaseUrl, string rawToken)
    {
        string trimmedBaseUrl = frontendBaseUrl.TrimEnd('/');
        return $"{trimmedBaseUrl}/verify-email?token={Uri.EscapeDataString(rawToken)}";
    }
}
