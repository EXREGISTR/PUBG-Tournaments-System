using System.Linq.Expressions;
using Domain.Tournaments;
using Domain.Tournaments.OrganizerPermissions;
using Domain.Tournaments.Stages;
using Domain.Tournaments.Teams;

namespace Application.Common.Repositories.Tournaments;

public record PagedList<T>(IReadOnlyCollection<T> List, int TotalCount);

public interface ITournamentsQueryRepository {
    public Task<bool> Exists(Guid tournamentId, CancellationToken token = default);
    
    public Task<List<Guid>> GetTournamentIdsWithParticipatingTeamLaterThanNow(
        Guid teamId, CancellationToken token = default);

    public Task<TProjection?> GetTournament<TProjection>(
        Guid id, 
        Expression<Func<Tournament, TProjection>> selector, 
        CancellationToken token = default);
    
    public Task<IReadOnlyCollection<TProjection>> GetStages<TProjection>(
        Guid tournamentId,
        Expression<Func<TournamentStageBase, TProjection>> selector,
        CancellationToken token = default);
    
    public Task<bool> IsOrganizerOfTournament(
        Guid organizerId, Guid tournamentId, 
        CancellationToken token = default);

    public Task<IReadOnlyCollection<OrganizerPermission>> GetOrganizerPermissions(
        Guid tournamentId,
        CancellationToken token = default);
    
    public Task<IReadOnlyCollection<TTeamProjection>> GetTeams<TTeamProjection>(
        Expression<Func<TournamentTeam, bool>> filter,
        Expression<Func<TournamentTeam, TTeamProjection>> selector,
        CancellationToken token = default);

    public Task<TTeamProjection?> GetTeam<TTeamProjection>(
        Guid tournamentTeamId,
        Expression<Func<TournamentTeam, TTeamProjection>> selector,
        CancellationToken token = default);

    public Task<PagedList<TProjection>> GetPagedTournaments<TProjection>(
        Func<IQueryable<Tournament>, IQueryable<TProjection>> querySelector,
        bool ignoreQueryFilters = false,
        int page = 1, int pageSize = 10,
        CancellationToken token = default);
}