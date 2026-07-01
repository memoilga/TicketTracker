using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Shouldly;
using TicketTracker.Api.Infrastructure;

namespace TicketTracker.IntegrationTests;

public static class TestAuth
{
    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static async Task BootstrapCsrfAsync(HttpClient client)
    {
        HttpResponseMessage response = await client.GetAsync("/health");
        string token = ExtractCsrfToken(response);
        client.DefaultRequestHeaders.Remove(AntiForgery.HeaderName);
        client.DefaultRequestHeaders.Add(AntiForgery.HeaderName, token);
    }

    public static async Task RegisterVerifyAndLoginAsync(HttpClient client, ApiFactory factory, string email, string password)
    {
        await BootstrapCsrfAsync(client);

        HttpResponseMessage signup = await client.PostAsJsonAsync("/api/auth/signup", new { email, password });
        signup.StatusCode.ShouldBe(HttpStatusCode.Created);

        string verificationUrl = factory.EmailSender.GetVerificationUrl(email);
        string verificationToken = ExtractToken(verificationUrl);
        HttpResponseMessage verify = await client.PostAsJsonAsync("/api/auth/verify-email", new { token = verificationToken });
        verify.StatusCode.ShouldBe(HttpStatusCode.OK);

        HttpResponseMessage login = await client.PostAsJsonAsync("/api/auth/login", new { email, password });
        login.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    public static string ExtractToken(string verificationUrl)
    {
        const string marker = "token=";
        int index = verificationUrl.IndexOf(marker, StringComparison.Ordinal);
        if (index < 0)
        {
            throw new InvalidOperationException("Verification URL does not contain a token.");
        }

        return Uri.UnescapeDataString(verificationUrl[(index + marker.Length)..]);
    }

    private static string ExtractCsrfToken(HttpResponseMessage response)
    {
        if (response.Headers.TryGetValues("Set-Cookie", out IEnumerable<string>? cookies))
        {
            string prefix = $"{AntiForgery.CookieName}=";
            foreach (string cookie in cookies)
            {
                if (cookie.StartsWith(prefix, StringComparison.Ordinal))
                {
                    string value = cookie[prefix.Length..];
                    int separator = value.IndexOf(';');
                    return separator >= 0 ? value[..separator] : value;
                }
            }
        }

        throw new InvalidOperationException("The anti-forgery cookie was not issued.");
    }
}
