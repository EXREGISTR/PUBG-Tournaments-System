using Application.Common;
using Application.Common.Repositories.Tournaments;
using Application.Tournaments.Extensions;
using Domain.Tournaments.Stages.QualificationRanges;
using MediatR;

namespace Application.Tournaments.UseCases.Queries.OrganizerPerspective.Stages;

public static class GetQualificationRanges {
    public record Request(Guid TournamentId, Guid StageId) : IRequest<IReadOnlyCollection<QualificationRangeView>>;

    public record QualificationRangeView(
        Guid Id, 
        Guid NextStageId,
        string NextStageTitle,
        int FromPlace,
        int ToPlace,
        QualificationRangeColor Color);
    
    internal sealed class Handler(
        IUserContext userContext,
        ITournamentsQueryRepository tournamentsRepository,
        ITournamentStagesQueryRepository stagesRepository) : IRequestHandler<Request, IReadOnlyCollection<QualificationRangeView>> {
        public async Task<IReadOnlyCollection<QualificationRangeView>> Handle(Request request, CancellationToken cancellationToken) {
            Guid organizerId = userContext.GetUserId();
            await tournamentsRepository.EnsureIsOrganizerOfTournament(request.TournamentId, organizerId, cancellationToken);
            
            var qualificationRanges = await stagesRepository
                .GetQualificationRangesIncludeNextStage(request.StageId, cancellationToken);
            
            return qualificationRanges
                .Select(x => new QualificationRangeView(
                    x.Id,
                    x.NextStage.Id,
                    x.NextStage.Information.Title,
                    x.FromPlace,
                    x.ToPlace,
                    x.Color))
                .ToArray();
        }
    }
}