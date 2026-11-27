using Application.Tournaments.UseCases.Commands.Stages;
using Application.Tournaments.UseCases.Queries.OrganizerPerspective.Stages;
using Application.Tournaments.UseCases.Queries.SharedViews;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Tournaments.OrganizerPerspective.Stages;

[Authorize]
[ApiController]
[Route("/tournaments/stages")]
public class TournamentStagesController(ISender sender) : ControllerBase {
    [HttpPost("add-common-stage-after")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddCommonStageAfter(
        [FromBody] AddCommonStageAfter.Request request, CancellationToken token) {
        var id = await sender.Send(request, token);
        return CreatedAtAction(nameof(GetStage), new { tournamentId = request.TournamentId, stageId = id }, id);
    }
        
    [HttpPost("add-group-stage-after")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddGroupStageAfter(
        [FromBody] AddGroupStageAfter.Request request, CancellationToken token) {
        var id = await sender.Send(request, token);
        return CreatedAtAction(nameof(GetStage), new { tournamentId = request.TournamentId, stageId = id }, id);
    }

    [HttpGet]
    [ProducesResponseType<GetStage.TournamentStageView>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStage(
        [FromQuery] Guid tournamentId, [FromQuery] Guid stageId, 
        CancellationToken token) {
        var request = new GetStage.Request(tournamentId, stageId);
        var stage = await sender.Send(request, token);
        return Ok(stage);
    }
    
    [HttpGet]
    [ProducesResponseType<TournamentStageCardView[]>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStages([FromQuery] Guid tournamentId, CancellationToken token) {
        var request = new GetStages.Request(tournamentId);
        var stages = await sender.Send(request, token);
        return Ok(stages);
    }
    
    [HttpPost("delete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteStage([FromBody] DeleteStage.Request request, CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
    
    [HttpPost("edit-common-stage")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EditCommonStage([FromBody] EditCommonStage.Request request, CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
    
    [HttpPost("edit-group-stage")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> EditGroupStage([FromBody] EditGroupStage.Request request, CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
    
    [HttpPost("edit-stage-info")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> EditStageInfo([FromBody] EditStageInfo.Request request, CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
    
    [HttpPost("edit-points-calculation-rules")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> EditPointsCalculationRules([FromBody] EditPointsCalculationRules.Request request, CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
    
    [HttpPost("move-stage-after")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> MoveStageAfter([FromBody] MoveStageAfter.Request request, CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
}