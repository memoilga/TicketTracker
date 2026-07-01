using TicketTracker.Infrastructure.Persistence;

namespace TicketTracker.Api.Infrastructure;

public static class HealthEndpoint
{
    public static IEndpointRouteBuilder MapHealthEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/health", async (AppDbContext dbContext, CancellationToken cancellationToken) =>
        {
            bool canConnect = await dbContext.Database.CanConnectAsync(cancellationToken);
            if (!canConnect)
            {
                return Results.Problem(detail: "Database is not reachable.", statusCode: StatusCodes.Status503ServiceUnavailable);
            }

            return Results.Ok(new HealthResponse("healthy"));
        });

        return app;
    }

    private sealed record HealthResponse(string Status);
}
