using Application.Common.Repositories.Tournaments;
using Domain.Common;
using Domain.Tournaments;
using Domain.Tournaments.ValueObjects;
using MediatR;

namespace Application.Tournaments.UseCases.Queries.UserPerspective;

public static class GetPublishedTournaments {
    public record Request(
        int Page, 
        int PageSize,
        PublishedTournamentsFilter Filter) 
        : IRequest<PagedList<TournamentCardView>>;
    
    public record PublishedTournamentsFilter(
        TournamentTime Time, 
        string? QueryString,
        Region? Region, 
        TournamentTier? Tier);
    
    public enum TournamentTime {
        Ongoing, Past, Future
    }

    public record TournamentCardView(
        Guid Id,
        TournamentInformation Information,
        TournamentRules Rules,
        TournamentState State);
    
    internal sealed class Handler(ITournamentsQueryRepository repository) 
        : IRequestHandler<Request, PagedList<TournamentCardView>> {
        public async Task<PagedList<TournamentCardView>> Handle(Request request, CancellationToken cancellationToken) {
            var (page, pageSize, filter) = request;
            
            var tournaments = await repository.GetPagedTournaments(
                query => {
                    var targetState = filter.Time switch {
                        TournamentTime.Ongoing => TournamentState.InProcess,
                        TournamentTime.Past    => TournamentState.Completed,
                        TournamentTime.Future  => TournamentState.Published,
                        _                                    => throw new ArgumentOutOfRangeException(nameof(filter), "Invalid Time in filter options")
                    };
                    
                    query = query.Where(x => x.State == targetState);

                    if (filter.QueryString != null) {
                        query = query.Where(x => x.Information.Title.Contains(filter.QueryString));
                    }
        
                    if (filter.Region != null) {
                        query = query.Where(x => x.Rules.Region == filter.Region);
                    }

                    if (filter.Tier != null) {
                        query = query.Where(x => x.Rules.Tier == filter.Tier);
                    }
                    
                    return query
                        .Select(x => new TournamentCardView(
                            x.Id, 
                            x.Information, 
                            x.Rules,
                            x.State));
                },
                ignoreQueryFilters: false,
                page, pageSize,
                cancellationToken);
            
            return tournaments;
        }
    }
}