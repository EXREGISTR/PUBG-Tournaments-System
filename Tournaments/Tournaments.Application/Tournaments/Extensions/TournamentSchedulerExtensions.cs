using Domain.Tournaments;

namespace Application.Tournaments.Extensions;

internal static class TournamentSchedulerExtensions {
    public static Task DeleteActiveJob(
        this ITournamentsScheduler scheduler, 
        Guid tournamentId, TournamentState state, bool isSupportRegistration,
        CancellationToken cancellationToken = default) =>
        state switch {
            TournamentState.Published => 
                isSupportRegistration 
                ? scheduler.DeleteOpenRegistrationJob(tournamentId, cancellationToken)
                : scheduler.DeleteStartingTournamentJob(tournamentId, cancellationToken),
            TournamentState.RegistrationOpened => scheduler.DeleteClosingRegistrationJob(tournamentId, cancellationToken),
            TournamentState.RegistrationClosed => scheduler.DeleteStartingTournamentJob(tournamentId, cancellationToken),
            _                                  => Task.CompletedTask
        };
}