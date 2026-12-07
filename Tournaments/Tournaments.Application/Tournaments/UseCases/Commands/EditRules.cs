using Application.Common;
using Application.Common.Repositories.Tournaments;
using Application.Tournaments.Extensions;
using Domain.Common;
using Domain.Tournaments.OrganizerPermissions;
using Domain.Tournaments.ValueObjects;
using MediatR;

namespace Application.Tournaments.UseCases.Commands;

public static class EditRules {
    public record Request(
        Guid TournamentId,
        TeamSizeDto TeamSize,
        Region Region,
        TournamentTier? Tier,
        DateTime StartDate,
        int DaysDuration,
        RegistrationInformationDto? RegistrationInformation)
        : IRequest;
    
    public record TeamSizeDto(
        TeamSizeType? Type,
        int? CustomValue); // not null when TeamSizeType == null
    
    public enum TeamSizeType {
        Duo, FourManSquads, FourManSquadsPlusCoach
    }
    
    public record RegistrationInformationDto(
        DateTime OpeningDate,
        TimeSpan Duration,
        int MinimumParticipantsCount,
        int MaximumParticipantsCount);

    
    internal sealed class Handler(
        IUserContext userContext,
        ITournamentsRepository tournamentsRepository,
        IUnitOfWork unitOfWork) 
        : IRequestHandler<Request> {
        public async Task Handle(Request request, CancellationToken cancellationToken) {
            var tournamentId = request.TournamentId;
            
            var userId = userContext.GetUserId();
            
            var tournament = await tournamentsRepository
                .Query()
                .IncludeOrganizerPermission(userId, OrganizerPermissionType.EditTournament)
                .GetById(tournamentId, cancellationToken);

            TournamentTeamSize teamSize;

            if (request.TeamSize.Type != null) {
                teamSize = request.TeamSize.Type switch {
                    TeamSizeType.Duo => TournamentTeamSize.Duo,
                    TeamSizeType.FourManSquads => TournamentTeamSize.FourManSquads,
                    TeamSizeType.FourManSquadsPlusCoach => TournamentTeamSize.FourManSquadsPlusCoach,
                    _ => throw new ArgumentOutOfRangeException(nameof(request), "Unknown TeamSizeType")
                };
            } else {
                teamSize = TournamentTeamSize.Create(request.TeamSize.CustomValue!.Value);
            }
            
            var utcNow = DateTime.UtcNow;
            
            var registrationInformation = request.RegistrationInformation != null 
                ? new RegistrationInformation(
                    request.RegistrationInformation.OpeningDate,
                    request.RegistrationInformation.Duration,
                    request.RegistrationInformation.MinimumParticipantsCount,
                    request.RegistrationInformation.MaximumParticipantsCount,
                    teamSize,
                    request.StartDate,
                    utcNow)
                : null;
            
            var rules = new TournamentRules(
                teamSize,
                request.Region, 
                request.Tier,
                request.StartDate,
                request.DaysDuration,
                registrationInformation,
                utcNow);
            
            tournament.EditRules(rules, userId, utcNow);
            
            await unitOfWork.SaveChanges(cancellationToken);
        }
    }
}