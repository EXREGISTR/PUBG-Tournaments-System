using Application.Tournaments.UseCases.Commands.Organizers;
using Application.Tournaments.UseCases.Queries.OrganizerPerspective;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Tournaments.OrganizerPerspective;

[Authorize]
[ApiController]
[Route("/tournaments/organizers")]
public class TournamentOrganizersController(ISender sender) : ControllerBase {
    [HttpPost("add-permissions")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddPermissions(
        [FromBody] AddPermissionsForOrganizer.Request request, 
        CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
    
    [HttpPost("remove-permissions")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemovePermissions(
        [FromBody] RemovePermissionsFromOrganizer.Request request, 
        CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }

    [HttpGet]
    [ProducesResponseType<GetOrganizers.OrganizerView[]>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrganizers([FromQuery] Guid tournamentId, CancellationToken token) {
        var request = new GetOrganizers.Request(tournamentId);
        var organizers = await sender.Send(request, token);
        return Ok(organizers);
    }
}