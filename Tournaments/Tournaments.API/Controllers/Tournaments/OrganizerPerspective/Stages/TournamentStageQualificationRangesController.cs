using Application.Tournaments.UseCases.Commands.Stages.QualificationRanges;
using Application.Tournaments.UseCases.Queries.OrganizerPerspective.Stages;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Tournaments.OrganizerPerspective.Stages;

[Authorize]
[ApiController]
[Route("tournaments/stages/qualification-ranges")]
public class TournamentStageQualificationRangesController(ISender sender) : ControllerBase {
    [HttpPost("add-range")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddRange([FromBody] AddQualificationRange.Request request, CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
    
    [HttpPost("delete-range")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteRange([FromBody] DeleteQualificationRange.Request request, CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
    
    [HttpPost("edit-range")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> EditRange([FromBody] EditQualificationRange.Request request, CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
    
    [HttpGet]
    [ProducesResponseType<GetQualificationRanges.QualificationRangeView[]>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> GetRanges([FromQuery] Guid tournamentId, [FromQuery] Guid stageId, CancellationToken token) {
        var request = new GetQualificationRanges.Request(tournamentId, stageId);
        var qualificationRanges = await sender.Send(request, token);
        return Ok(qualificationRanges);
    }
}