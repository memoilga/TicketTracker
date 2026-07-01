using System.Net;
using System.Net.Http.Json;
using Shouldly;
using TicketTracker.Api.Features.Epics;
using TicketTracker.Api.Features.Teams;
using TicketTracker.Api.Features.Tickets;

namespace TicketTracker.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class TicketWorkflowTests
{
    private const string Password = "Password123";

    private readonly ApiFactory _factory;

    public TicketWorkflowTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Board_workflow_persists_state_and_blocks_team_delete()
    {
        HttpClient client = await CreateAuthenticatedClientAsync();

        TeamResponse team = await CreateTeamAsync(client);

        HttpResponseMessage ticketResponse = await client.PostAsJsonAsync(
            $"/api/teams/{team.Id}/tickets",
            new { type = "bug", title = "Cannot log in", body = "Reproduction steps" });
        ticketResponse.StatusCode.ShouldBe(HttpStatusCode.Created);
        TicketResponse ticket = (await ticketResponse.Content.ReadFromJsonAsync<TicketResponse>(TestAuth.JsonOptions))!;
        ticket.State.ShouldBe("new");

        HttpResponseMessage patchResponse = await client.PatchAsJsonAsync(
            $"/api/tickets/{ticket.Id}/state",
            new { state = "in_progress" });
        patchResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        TicketResponse moved = (await patchResponse.Content.ReadFromJsonAsync<TicketResponse>(TestAuth.JsonOptions))!;
        moved.State.ShouldBe("in_progress");

        List<TicketResponse>? board = await client.GetFromJsonAsync<List<TicketResponse>>(
            $"/api/teams/{team.Id}/tickets",
            TestAuth.JsonOptions);
        board.ShouldNotBeNull();
        board!.ShouldContain(item => item.Id == ticket.Id && item.State == "in_progress");

        HttpResponseMessage deleteTeam = await client.DeleteAsync($"/api/teams/{team.Id}");
        deleteTeam.StatusCode.ShouldBe(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Creating_ticket_with_epic_from_another_team_is_rejected()
    {
        HttpClient client = await CreateAuthenticatedClientAsync();

        TeamResponse teamA = await CreateTeamAsync(client);
        TeamResponse teamB = await CreateTeamAsync(client);

        HttpResponseMessage epicResponse = await client.PostAsJsonAsync(
            $"/api/teams/{teamB.Id}/epics",
            new { title = "Epic B" });
        epicResponse.StatusCode.ShouldBe(HttpStatusCode.Created);
        EpicResponse epicB = (await epicResponse.Content.ReadFromJsonAsync<EpicResponse>(TestAuth.JsonOptions))!;

        HttpResponseMessage ticketResponse = await client.PostAsJsonAsync(
            $"/api/teams/{teamA.Id}/tickets",
            new { type = "feature", epicId = epicB.Id, title = "Mismatched", body = "Body" });

        ticketResponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    private async Task<HttpClient> CreateAuthenticatedClientAsync()
    {
        HttpClient client = _factory.CreateClient();
        string email = $"user-{Guid.NewGuid():N}@example.com";
        await TestAuth.RegisterVerifyAndLoginAsync(client, _factory, email, Password);
        return client;
    }

    private static async Task<TeamResponse> CreateTeamAsync(HttpClient client)
    {
        HttpResponseMessage response = await client.PostAsJsonAsync("/api/teams", new { name = $"Team-{Guid.NewGuid():N}" });
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<TeamResponse>(TestAuth.JsonOptions))!;
    }
}
