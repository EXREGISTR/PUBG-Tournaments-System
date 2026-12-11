using Application.Common.Repositories.Tournaments;
using Application.Tournaments.UseCases.Queries.SharedViews;
using Application.Tournaments.UseCases.Queries.UserPerspective;
using Application.Tournaments.UseCases.Queries.UserPerspective.Stages;
using Application.Tournaments.UseCases.Queries.UserPerspective.Stages.Stats;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using GetTeams = Application.Tournaments.UseCases.Queries.UserPerspective.GetTeams;

namespace API.Controllers.Tournaments.UserPerspective;

[ApiController]
[Route("tournaments/published")]
public class PublishedTournamentsController(ISender sender) : ControllerBase {
    [HttpGet("{tournamentId:guid}")]
    [ProducesResponseType<GetPublicTournament.TournamentView>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTournament(Guid tournamentId, CancellationToken token) {
        var request = new GetPublicTournament.Request(tournamentId);
        var tournament = await sender.Send(request, token);
        return Ok(tournament);
    }
    
    [HttpPost]
    [ProducesResponseType<PagedList<GetPublishedTournaments.TournamentCardView>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTournaments(
        [FromQuery] int page, [FromQuery] int pageSize,
        [FromBody] PublishedTournamentsFilter filter, 
        CancellationToken token) {
        var request = new GetPublishedTournaments.Request(page, pageSize, filter);
        var tournament = await sender.Send(request, token);
        return Ok(tournament);
    }
    
    
    [HttpGet("{tournamentId:guid}/teams")]
    [ProducesResponseType<TournamentTeamView>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> GetTeams(Guid tournamentId, CancellationToken token) {
        var request = new GetTeams.Request(tournamentId);
        var teams = await sender.Send(request, token);
        return Ok(teams);
    }
    
    [HttpGet("teams/{tournamentTeamId:guid}")]
    [ProducesResponseType<GetTeam.TeamView>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> GetTeam(Guid tournamentTeamId, CancellationToken token) {
        var request = new GetTeam.Request(tournamentTeamId);
        var team = await sender.Send(request, token);
        return Ok(team);
    }
    
    
    [HttpGet("{tournamentId:guid}/stages")]
    [ProducesResponseType<TournamentStageCardView[]>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStages(Guid tournamentId, CancellationToken token) {
        var request = new GetStages.Request(tournamentId);
        var stages = await sender.Send(request, token);
        return Ok(stages);
    }
    
    [HttpGet("{tournamentId:guid}/stages/{stageId:guid}")]
    [ProducesResponseType<GetStage.TournamentStageView>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStage(Guid tournamentId, Guid stageId, CancellationToken token) {
        var request = new GetStage.Request(tournamentId, stageId);
        var stage = await sender.Send(request, token);
        return Ok(stage);
    }
    
    [HttpGet("{tournamentId:guid}/stages/{stageId:guid}/teams")]
    [ProducesResponseType<GetStageTeams.TeamView[]>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> GetStageTeams(Guid tournamentId, Guid stageId, CancellationToken token) {
        var request = new GetStageTeams.Request(tournamentId, stageId);
        var teams = await sender.Send(request, token);
        return Ok(teams);
    }
    
    [HttpGet("{tournamentId:guid}/stages/{stageId:guid}/matches")]
    [ProducesResponseType<GetMatches.MatchCardView[]>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> GetMatches(
        Guid tournamentId, Guid stageId,
        [FromQuery] int[] groups,
        CancellationToken token) {
        var request = new GetMatches.Request(tournamentId, stageId, groups);
        var matches = await sender.Send(request, token);
        return Ok(matches);
    }
    
    [HttpGet("{tournamentId:guid}/stages/{stageId:guid}/leaderboard")]
    [ProducesResponseType<GetLeaderboard.LeaderboardView>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> GetLeaderboard(
        Guid tournamentId, Guid stageId,
        [FromQuery] int[] groups,
        CancellationToken token) {
        var request = new GetLeaderboard.Request(tournamentId, stageId, groups);
        var leaderboard = await sender.Send(request, token);
        return Ok(leaderboard);
    }
    
    [HttpGet("{tournamentId:guid}/stages/{stageId:guid}/stats-filter")]
    [ProducesResponseType<GetStatsFilter.Filter>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> GetStatsFilter(
        Guid tournamentId, Guid stageId,
        [FromQuery] int[] groups,
        CancellationToken token) {
        var request = new GetStatsFilter.Request(tournamentId, stageId, groups);
        var filter = await sender.Send(request, token);
        return Ok(filter);
    }
    
    [HttpPost("{tournamentId:guid}/stages/{stageId:guid}/players-stats")]
    [ProducesResponseType<GetPlayersStats.PlayerStatsView[]>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> GetPlayersStats(
        Guid tournamentId, Guid stageId,
        [FromBody] StatsFilter filter,
        [FromQuery] int[] groups,
        CancellationToken token) {
        var request = new GetPlayersStats.Request(tournamentId, stageId, filter, groups);
        var playersStats = await sender.Send(request, token);
        return Ok(playersStats);
    }
    
    [HttpPost("{tournamentId:guid}/stages/{stageId:guid}/teams-stats")]
    [ProducesResponseType<GetTeamsStats.TeamStatsView[]>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> GetTeamsStats(
        Guid tournamentId, Guid stageId,
        [FromBody] StatsFilter filter,
        [FromQuery] int[] groups,
        CancellationToken token) {
        var request = new GetTeamsStats.Request(tournamentId, stageId, filter, groups);
        var teamsStats = await sender.Send(request, token);
        return Ok(teamsStats);
    }
}