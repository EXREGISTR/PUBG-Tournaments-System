using Application.Common;
using Application.Common.Repositories.Tournaments;
using Application.Tournaments.Extensions;
using Application.Tournaments.UseCases.Queries.SharedViews;
using Domain.Tournaments.Stages.QualificationRanges;
using MediatR;

namespace Application.Tournaments.UseCases.Queries.OrganizerPerspective.Stages;

public static class GetStages {
    public record Request(Guid TournamentId) : IRequest<IReadOnlyCollection<TournamentStageCardView>>;
    
    internal sealed class Handler(
        IUserContext userContext,
        ITournamentsQueryRepository repository) : IRequestHandler<Request, IReadOnlyCollection<TournamentStageCardView>> {
        public async Task<IReadOnlyCollection<TournamentStageCardView>> Handle(Request request, CancellationToken cancellationToken) {
            Guid organizerId = userContext.GetUserId();
            await repository.EnsureIsOrganizerOfTournament(request.TournamentId, organizerId, cancellationToken);
            
            var stages = await repository.GetStages(
                request.TournamentId,
                stage => new TournamentStageCardView(
                    stage.Id,
                    stage.Information.Title,
                    stage.Order),
                cancellationToken);

            return stages;
        }
    }
}