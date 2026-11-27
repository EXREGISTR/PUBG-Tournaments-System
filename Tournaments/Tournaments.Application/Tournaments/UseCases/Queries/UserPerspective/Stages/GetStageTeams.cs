using Application.Common.Repositories.Tournaments;
using Application.Tournaments.Extensions;
using Application.Tournaments.UseCases.Queries.SharedViews;
using Domain.Tournaments;
using MediatR;

namespace Application.Tournaments.UseCases.Queries.UserPerspective.Stages;

public static class GetStageTeams {
    public record Request(Guid TournamentId, Guid StageId) : IRequest<IReadOnlyCollection<TeamView>>;

    public record TeamView(TournamentTeamView Team, int? GroupNumber, int AdditivePoints);
    
    internal sealed class Handler(
        ITournamentsQueryRepository tournamentsRepository,
        ITournamentStagesQueryRepository stagesRepository) 
        : IRequestHandler<Request, IReadOnlyCollection<TeamView>> {
        public async Task<IReadOnlyCollection<TeamView>> Handle(Request request, CancellationToken cancellationToken) {
            await tournamentsRepository.EnsureBetweenStates(
                request.TournamentId,
                TournamentState.Published, TournamentState.Completed,
                cancellationToken);
            
            var teams = await stagesRepository
                .GetTeamsIncludeTournamentTeam(request.StageId, token: cancellationToken);
            
            return teams
                .Select(team => new TeamView(
                    new TournamentTeamView(
                        team.TournamentTeam.Id,
                        team.TournamentTeam.Tag,
                        team.TournamentTeam.Title,
                        team.TournamentTeam.LogotypeUrl,
                        team.TournamentTeam.Region,
                        team.TournamentTeam.OriginalTeamId),
                    team.GroupNumber,
                    team.AdditivePoints))
                .ToArray();
        }
    }
}