using Application.Common;
using Application.Common.Repositories.Tournaments;
using MediatR;

namespace Application.Tournaments.UseCases.Queries.OrganizerPerspective;

public static class GetDeletedTournaments {
    public record Request(int Page, int PageSize) : IRequest<PagedList<TournamentCardView>>;
    
    public record TournamentCardView(
        Guid Id,
        string Title,
        string? ImageUrl,
        DateTime CreatedAt,
        DateTime DeletedAt);
    
    internal sealed class Handler(
        IUserContext userContext,
        ITournamentsQueryRepository repository) 
        : IRequestHandler<Request, PagedList<TournamentCardView>> {
        public async Task<PagedList<TournamentCardView>> Handle(Request request, CancellationToken cancellationToken) {
            var organizerId = userContext.GetUserId();

            var response = await repository.GetPagedTournaments(
                query => {
                    query = query
                        .Where(x => x.OrganizerPermissions.Any(y => y.UserId == organizerId))
                        .Where(x => x.DeletedAt != null);

                    return query
                        .Select(x => new TournamentCardView(
                            x.Id,
                            x.Information.Title,
                            x.Information.ImageUrl,
                            x.CreatedAt,
                            x.DeletedAt!.Value));
                },
                ignoreQueryFilters: true,
                request.Page, request.PageSize,
                cancellationToken);
            
            return response;
        }
    }
}