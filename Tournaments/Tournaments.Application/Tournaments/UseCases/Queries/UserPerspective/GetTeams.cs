using Application.Common.Repositories.Tournaments;
using Application.Tournaments.Extensions;
using Application.Tournaments.UseCases.Queries.SharedViews;
using Domain.Tournaments;
using MediatR;

namespace Application.Tournaments.UseCases.Queries.UserPerspective;

public static class GetTeams {
    public record Request(Guid TournamentId) : IRequest<IReadOnlyCollection<TournamentTeamView>>;
    
    internal sealed class Handler(ITournamentsQueryRepository repository) 
        : IRequestHandler<Request, IReadOnlyCollection<TournamentTeamView>> {
        public async Task<IReadOnlyCollection<TournamentTeamView>> Handle(Request request, CancellationToken cancellationToken) {
            await repository.EnsureBetweenStates(
                request.TournamentId,
                TournamentState.Published, TournamentState.Completed,
                cancellationToken);
            
            var teams = await repository.GetTeams(
                team => team.TournamentId == request.TournamentId,
                team => new TournamentTeamView(
                    team.Id,
                    team.Tag,
                    team.Title,
                    team.LogotypeUrl,
                    team.Region,
                    team.OriginalTeamId),
                cancellationToken);
            
            return teams;
        }
    }
}