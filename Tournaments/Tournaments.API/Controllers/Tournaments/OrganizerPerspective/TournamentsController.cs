using Application.Common.Repositories.Tournaments;
using Application.Tournaments.UseCases.Commands;
using Application.Tournaments.UseCases.Queries.OrganizerPerspective;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Tournaments.OrganizerPerspective;

[Authorize]
[ApiController]
[Route("tournaments")]
public class TournamentsController(ISender sender) : ControllerBase {
    [HttpPost("create")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateTournament(
        [FromBody] Create.Request request, 
        CancellationToken token) {
        var tournamentId = await sender.Send(request, token);
        return CreatedAtAction(nameof(GetTournament), new { tournamentId }, tournamentId);
    }
    
    [HttpPost("edit-content")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> EditContent(
        [FromBody] EditContent.Request request, 
        CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
    
    [HttpPost("edit-rules")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> EditRules(
        [FromBody] EditRules.Request request, 
        CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }

    [HttpGet]
    [ProducesResponseType<GetTournamentForOrganizer.TournamentView>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTournament([FromQuery] Guid tournamentId, CancellationToken token) {
        var request = new GetTournamentForOrganizer.Request(tournamentId);
        var tournament = await sender.Send(request, token);
        return Ok(tournament);
    }
    
    [HttpPost]
    [ProducesResponseType<PagedList<GetTournamentsForOrganizer.TournamentCardView>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTournaments(
        [FromQuery] int page, [FromQuery] int pageSize, 
        [FromBody] GetTournamentsForOrganizer.TournamentsForOrganizerFilter filter,
        CancellationToken token) {
        var request = new GetTournamentsForOrganizer.Request(page, pageSize, filter);
        var tournaments = await sender.Send(request, token);
        return Ok(tournaments);
    }
    
    [HttpGet("deleted")]
    [ProducesResponseType<PagedList<GetDeletedTournaments.TournamentCardView>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDeletedTournaments(
        [FromQuery] int page, [FromQuery] int pageSize,
        CancellationToken token) {
        var request = new GetDeletedTournaments.Request(page, pageSize);
        var tournaments = await sender.Send(request, token);
        return Ok(tournaments);
    }

    [HttpPost("publish")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Publish([FromBody] Publish.Request request, CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
    
    [HttpPost("cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel([FromBody] Cancel.Request request, CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
    
    [HttpPost("delete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete([FromBody] Delete.Request request, CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
    
    [HttpPost("recover")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Recover([FromBody] Recover.Request request, CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
}