using System.Net;
using System.Net.Http.Json;
using Shouldly;
using TicketTracker.Api.Infrastructure;

namespace TicketTracker.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class CsrfTests
{
    private const string Password = "Password123";

    private readonly ApiFactory _factory;

    public CsrfTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Mutating_request_without_anti_forgery_header_is_rejected()
    {
        HttpClient client = _factory.CreateClient();
        string email = $"csrf-{Guid.NewGuid():N}@example.com";
        await TestAuth.RegisterVerifyAndLoginAsync(client, _factory, email, Password);

        client.DefaultRequestHeaders.Remove(AntiForgery.HeaderName);

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/teams", new { name = $"NoCsrf-{Guid.NewGuid():N}" });

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }
}
