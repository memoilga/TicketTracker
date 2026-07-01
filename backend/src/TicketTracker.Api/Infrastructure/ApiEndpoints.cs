using TicketTracker.Api.Features.Auth.CurrentUser;
using TicketTracker.Api.Features.Auth.Login;
using TicketTracker.Api.Features.Auth.Logout;
using TicketTracker.Api.Features.Auth.ResendVerification;
using TicketTracker.Api.Features.Auth.SignUp;
using TicketTracker.Api.Features.Auth.VerifyEmail;
using TicketTracker.Api.Features.Comments.AddComment;
using TicketTracker.Api.Features.Comments.ListComments;
using TicketTracker.Api.Features.Epics.CreateEpic;
using TicketTracker.Api.Features.Epics.DeleteEpic;
using TicketTracker.Api.Features.Epics.GetEpic;
using TicketTracker.Api.Features.Epics.ListEpics;
using TicketTracker.Api.Features.Epics.UpdateEpic;
using TicketTracker.Api.Features.Teams.CreateTeam;
using TicketTracker.Api.Features.Teams.DeleteTeam;
using TicketTracker.Api.Features.Teams.GetTeam;
using TicketTracker.Api.Features.Teams.ListTeams;
using TicketTracker.Api.Features.Teams.RenameTeam;
using TicketTracker.Api.Features.Tickets.CreateTicket;
using TicketTracker.Api.Features.Tickets.DeleteTicket;
using TicketTracker.Api.Features.Tickets.GetTicket;
using TicketTracker.Api.Features.Tickets.ListTickets;
using TicketTracker.Api.Features.Tickets.UpdateTicket;
using TicketTracker.Api.Features.Tickets.UpdateTicketState;

namespace TicketTracker.Api.Infrastructure;

public static class ApiEndpoints
{
    public static IEndpointRouteBuilder MapApiEndpoints(this IEndpointRouteBuilder app)
    {
        SignUpEndpoint.Map(app);
        LoginEndpoint.Map(app);
        LogoutEndpoint.Map(app);
        CurrentUserEndpoint.Map(app);
        VerifyEmailEndpoint.Map(app);
        ResendVerificationEndpoint.Map(app);

        CreateTeamEndpoint.Map(app);
        ListTeamsEndpoint.Map(app);
        GetTeamEndpoint.Map(app);
        RenameTeamEndpoint.Map(app);
        DeleteTeamEndpoint.Map(app);

        CreateEpicEndpoint.Map(app);
        ListEpicsEndpoint.Map(app);
        GetEpicEndpoint.Map(app);
        UpdateEpicEndpoint.Map(app);
        DeleteEpicEndpoint.Map(app);

        CreateTicketEndpoint.Map(app);
        ListTicketsEndpoint.Map(app);
        GetTicketEndpoint.Map(app);
        UpdateTicketEndpoint.Map(app);
        UpdateTicketStateEndpoint.Map(app);
        DeleteTicketEndpoint.Map(app);

        AddCommentEndpoint.Map(app);
        ListCommentsEndpoint.Map(app);

        return app;
    }
}
