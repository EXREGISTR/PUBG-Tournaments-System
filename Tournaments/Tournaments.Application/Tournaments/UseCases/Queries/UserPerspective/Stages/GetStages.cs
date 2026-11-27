using Application.Common.Repositories.Tournaments;
using Application.Tournaments.Extensions;
using Application.Tournaments.UseCases.Queries.SharedViews;
using Domain.Tournaments;
using MediatR;

namespace Application.Tournaments.UseCases.Queries.UserPerspective.Stages;

public static class GetStages {
    public record Request(Guid TournamentId) : IRequest<IReadOnlyCollection<TournamentStageCardView>>;
    
    internal sealed class Handler(
        ITournamentsQueryRepository tournamentsRepository) 
        : IRequestHandler<Request, IReadOnlyCollection<TournamentStageCardView>> {
        public async Task<IReadOnlyCollection<TournamentStageCardView>> Handle(Request request, CancellationToken cancellationToken) {
            await tournamentsRepository.EnsureBetweenStates(
                request.TournamentId, 
                TournamentState.Published, TournamentState.Cancelled,
                cancellationToken);
            
            var stages = await tournamentsRepository.GetStages(
                request.TournamentId, 
                stage => new TournamentStageCardView(stage.Id, stage.Information.Title, stage.Order),
                cancellationToken);

            return stages;
        }
    }
}