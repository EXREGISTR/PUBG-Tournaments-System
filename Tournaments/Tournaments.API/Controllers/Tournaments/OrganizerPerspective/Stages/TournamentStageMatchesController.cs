using Application.Tournaments.UseCases.Commands.Stages.Matches;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Tournaments.OrganizerPerspective.Stages;

[Authorize]
[ApiController]
[Route("/tournaments/stages/matches")]
public class TournamentStageMatchesController(ISender sender) : ControllerBase {
    [HttpPost("load")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Load([FromBody] LoadMatch.Request request, CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
    
    [HttpPost("edit-match-map")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> EditMap([FromBody] EditMatchMap.Request request, CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
}