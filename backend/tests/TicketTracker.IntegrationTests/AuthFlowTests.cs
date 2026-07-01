using System.Net;
using System.Net.Http.Json;
using Shouldly;
using TicketTracker.Api.Features.Auth;

namespace TicketTracker.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class AuthFlowTests
{
    private const string Password = "Password123";

    private readonly ApiFactory _factory;

    public AuthFlowTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Signup_then_verify_then_login_succeeds()
    {
        HttpClient client = _factory.CreateClient();
        string email = $"user-{Guid.NewGuid():N}@example.com";
        await TestAuth.BootstrapCsrfAsync(client);

        HttpResponseMessage signup = await client.PostAsJsonAsync("/api/auth/signup", new { email, password = Password });
        signup.StatusCode.ShouldBe(HttpStatusCode.Created);

        HttpResponseMessage loginBeforeVerify = await client.PostAsJsonAsync("/api/auth/login", new { email, password = Password });
        loginBeforeVerify.StatusCode.ShouldBe(HttpStatusCode.Forbidden);

        string verificationUrl = _factory.EmailSender.GetVerificationUrl(email);
        string verificationToken = TestAuth.ExtractToken(verificationUrl);
        HttpResponseMessage verify = await client.PostAsJsonAsync("/api/auth/verify-email", new { token = verificationToken });
        verify.StatusCode.ShouldBe(HttpStatusCode.OK);

        HttpResponseMessage login = await client.PostAsJsonAsync("/api/auth/login", new { email, password = Password });
        login.StatusCode.ShouldBe(HttpStatusCode.OK);

        AuthUserResponse? user = await login.Content.ReadFromJsonAsync<AuthUserResponse>(TestAuth.JsonOptions);
        user.ShouldNotBeNull();
        user!.Email.ShouldBe(email);
        user.IsEmailVerified.ShouldBeTrue();
    }

    [Fact]
    public async Task Verify_with_unknown_token_returns_not_found()
    {
        HttpClient client = _factory.CreateClient();
        await TestAuth.BootstrapCsrfAsync(client);

        HttpResponseMessage verify = await client.PostAsJsonAsync("/api/auth/verify-email", new { token = "unknown-token" });

        verify.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
