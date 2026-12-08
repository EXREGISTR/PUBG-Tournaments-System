using Application.Common;
using Application.Common.Clients;
using Application.Common.Extensions;
using Application.Common.Repositories.Tournaments;
using Application.Tournaments.Extensions;
using Domain.Tournaments.OrganizerPermissions;
using MediatR;

namespace Application.Tournaments.UseCases.Commands.Organizers;

public static class RemovePermissionsFromOrganizer {
    public record Request(
        Guid TournamentId, 
        Guid TargetOrganizerId,
        IReadOnlyCollection<OrganizerPermissionType> Permissions) : IRequest;
    
    internal sealed class Handler(
        IUserContext userContext,
        IUsersClient usersClient,
        ITournamentsRepository tournamentsRepository, 
        IUnitOfWork unitOfWork)
        : IRequestHandler<Request> {
        public async Task Handle(Request request, CancellationToken cancellationToken) {
            var (tournamentId, targetOrganizerId, permissions) = request;
            await usersClient.EnsureExistsUser(targetOrganizerId, cancellationToken);

            var initiatorId = userContext.GetUserId();
            var tournament = await tournamentsRepository.Query()
                .IncludeOrganizerPermissions(x => 
                    (x.UserId == initiatorId && permissions.Append(OrganizerPermissionType.PermissionsManagement).Contains(x.Type)) || 
                    (x.UserId == targetOrganizerId && permissions.Contains(x.Type)))
                .GetById(tournamentId, cancellationToken);
            
            tournament.RemovePermissions(initiatorId, targetOrganizerId, permissions);
            await unitOfWork.SaveChanges(cancellationToken);
        }
    }
}