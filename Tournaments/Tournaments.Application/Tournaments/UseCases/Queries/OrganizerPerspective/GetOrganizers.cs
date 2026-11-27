using Application.Common;
using Application.Common.Repositories.Tournaments;
using Application.Tournaments.Extensions;
using Domain.Tournaments.OrganizerPermissions;
using MediatR;

namespace Application.Tournaments.UseCases.Queries.OrganizerPerspective;

public static class GetOrganizers {
    public record Request(Guid TournamentId) : IRequest<IReadOnlyCollection<OrganizerView>>;
    
    public record OrganizerView(
        Guid UserId,
        IReadOnlyCollection<OrganizerPermissionType> Permissions);

    internal sealed class Handler(
        IUserContext userContext,
        ITournamentsQueryRepository repository)
        : IRequestHandler<Request, IReadOnlyCollection<OrganizerView>> {
        public async Task<IReadOnlyCollection<OrganizerView>> Handle(Request request, CancellationToken cancellationToken) {
            Guid organizerId = userContext.GetUserId();
            await repository.EnsureIsOrganizerOfTournament(request.TournamentId, organizerId, cancellationToken);

            var permissions = await repository.GetOrganizerPermissions(
                request.TournamentId, cancellationToken);

            var organizers = permissions
                .GroupBy(x => x.UserId)
                .Select(group =>
                    new OrganizerView(
                        group.Key,
                        group
                            .Select(o => o.Type)
                            .ToList()))
                .ToList();
            
            return organizers;
        }
    }
}