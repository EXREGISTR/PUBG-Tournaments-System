using Application.Common;
using Application.Common.Repositories.Tournaments;
using Domain.Common;
using Domain.Tournaments;
using Domain.Tournaments.ValueObjects;
using MediatR;

namespace Application.Tournaments.UseCases.Queries.OrganizerPerspective;

public static class GetTournamentsForOrganizer {
    public record Request(
        int Page, 
        int PageSize, 
        TournamentsForOrganizerFilter Filter) 
        : IRequest<PagedList<TournamentCardView>>;
    
    public record TournamentsForOrganizerFilter(TournamentState? State, Region? Region, TournamentTier? Tier);
    
    public record TournamentCardView(
        Guid Id, 
        TournamentInformation Information, 
        TournamentRules Rules,
        TournamentState State,
        DateTime CreatedAt,
        DateTime? LastEditedAt,
        DateTime? DeletedAt);
    
    internal sealed class Handler(
        IUserContext userContext,
        ITournamentsQueryRepository repository) 
        : IRequestHandler<Request, PagedList<TournamentCardView>> {
        public async Task<PagedList<TournamentCardView>> Handle(
            Request request, CancellationToken cancellationToken) {
            var (page, pageSize, filter) = request;
            var organizerId = userContext.GetUserId();
            
            var response = await repository.GetPagedTournaments(
                query => {
                    query = query
                        .Where(x => x.OrganizerPermissions.Any(y => y.UserId == organizerId));
                    
                    if (filter.State != null) {
                        query = query.Where(x => x.State == filter.State);
                    }

                    if (filter.Region != null) {
                        query = query.Where(x => x.Rules.Region == filter.Region);
                    }

                    if (filter.Tier != null) {
                        query = query.Where(x => x.Rules.Tier == filter.Tier);
                    }

                    return query
                        .Select(tournament => new TournamentCardView(
                            tournament.Id,
                            tournament.Information,
                            tournament.Rules,
                            tournament.State,
                            tournament.CreatedAt,
                            tournament.LastEditedAt,
                            tournament.DeletedAt));
                },
                ignoreQueryFilters: false,
                page, pageSize,
                cancellationToken);
            
            return response;
        }
    }
}