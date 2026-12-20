using System.Linq.Expressions;
using Application.Common.Repositories.Tournaments;
using Domain.Tournaments;
using Domain.Tournaments.OrganizerPermissions;
using Domain.Tournaments.Stages;
using Domain.Tournaments.Teams;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database.Repositories.Tournaments;

internal sealed class TournamentsQueryRepository(AppDbContext dbContext) : ITournamentsQueryRepository {
    public Task<bool> Exists(Guid tournamentId, CancellationToken token = default) => 
        dbContext.Tournaments.AnyAsync(x => x.Id == tournamentId, token);

    public Task<List<Guid>> GetTournamentIdsWithParticipatingTeamLaterThanNow(
        Guid teamId, 
        CancellationToken token = default) =>
        dbContext.Tournaments
            .Where(x => 
                x.State == TournamentState.InProcess || 
                x.State == TournamentState.Published && x.Rules.StartDate >= DateTime.UtcNow)
            .Where(x => x.Teams.Any(team => team.Id == teamId))
            .Select(x => x.Id)
            .ToListAsync(token);

    public Task<TProjection?> GetTournament<TProjection>(
        Guid id, 
        Expression<Func<Tournament, TProjection>> selector,
        CancellationToken token = default) =>
        dbContext.Tournaments
            .Where(x => x.Id == id)
            .Select(selector)
            .FirstOrDefaultAsync(token);

    public async Task<IReadOnlyCollection<TProjection>> GetStages<TProjection>(
        Guid tournamentId, 
        Expression<Func<TournamentStageBase, TProjection>> selector, 
        CancellationToken token = default) {
        var stages = await dbContext.Set<TournamentStageBase>()
            .Where(x => x.TournamentId == tournamentId)
            .Select(selector)
            .ToListAsync(token);
        
        return stages;
    }

    public Task<bool> IsOrganizerOfTournament(
        Guid organizerId, Guid tournamentId, 
        CancellationToken token = default) =>
        dbContext.Tournaments
            .Where(x => x.Id == tournamentId)
            .Where(x => x.OrganizerPermissions.Any(o => o.UserId == organizerId))
            .AnyAsync(token);

    public async Task<IReadOnlyCollection<OrganizerPermission>> GetOrganizerPermissions(Guid tournamentId, CancellationToken token = default) {
        var permissions = await dbContext.Set<OrganizerPermission>()
            .AsNoTracking()
            .Where(x => x.TournamentId == tournamentId)
            .ToListAsync(token);

        return permissions;
    }

    public async Task<IReadOnlyCollection<TProjection>> GetTeams<TProjection>(
        Expression<Func<TournamentTeam, bool>> filter,
        Expression<Func<TournamentTeam, TProjection>> selector,
        CancellationToken token = default) {
        var teams = await dbContext.Set<TournamentTeam>()
            .Where(filter)
            .Select(selector)
            .ToListAsync(token);
        
        return teams;
    }

    public Task<TTeamProjection?> GetTeam<TTeamProjection>(
        Guid tournamentTeamId,
        Expression<Func<TournamentTeam, TTeamProjection>> selector, 
        CancellationToken token = default) =>
        dbContext.Set<TournamentTeam>()
            .Where(x => x.Id == tournamentTeamId)
            .Select(selector)
            .FirstOrDefaultAsync(token);

    public async Task<PagedList<TProjection>> GetPagedTournaments<TProjection>(
        Func<IQueryable<Tournament>, IQueryable<TProjection>> querySelector,
        bool ignoreQueryFilters = false,
        int page = 1, int pageSize = 10,
        CancellationToken token = default) {
        var query = dbContext.Tournaments.AsNoTracking();
        
        if (ignoreQueryFilters) {
            query = query.IgnoreQueryFilters();
        }
        
        var projectedQuery = querySelector(query);
        
        var totalCount = await projectedQuery.CountAsync(token);

        if (totalCount == 0) return new PagedList<TProjection>([], 0);
        
        var tournaments = await projectedQuery
            .ApplyPagedPagination(page, pageSize)
            .ToListAsync(token);
        
        return new PagedList<TProjection>(tournaments, totalCount);
    }
}