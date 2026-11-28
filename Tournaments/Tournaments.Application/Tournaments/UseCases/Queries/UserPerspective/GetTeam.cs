using Application.Common.Repositories.Tournaments;
using Domain.Common;
using Domain.Common.Extensions;
using MediatR;

namespace Application.Tournaments.UseCases.Queries.UserPerspective;

public static class GetTeam {
    public record Request(Guid TournamentTeamId) : IRequest<TeamView>;

    public record TeamView(
        Guid Id,
        string Tag,
        string Title,
        string? LogotypeUrl,
        TeamMemberView[] Members);

    public record TeamMemberView(
        Guid Id,
        string Nickname,
        string? AvatarUrl);

    internal sealed class Handler(
        ITournamentsQueryRepository repository) : IRequestHandler<Request, TeamView> {
        public async Task<TeamView> Handle(Request request, CancellationToken cancellationToken) {
            var team = await repository.GetTeam(
                request.TournamentTeamId, 
                x => new TeamView(
                    x.Id,
                    x.Tag,
                    x.Title,
                    x.LogotypeUrl,
                    x.Members
                        .Select(m => new TeamMemberView(
                            m.Id,
                            m.Nickname,
                            m.AvatarUrl))
                        .ToArray()),
                cancellationToken);

            return team ?? throw ExceptionFactories.TournamentTeam.NotFound();
        }
    }
}