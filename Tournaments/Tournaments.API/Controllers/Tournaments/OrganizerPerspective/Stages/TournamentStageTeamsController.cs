using Application.Tournaments.UseCases.Commands.Stages.Teams;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Tournaments.OrganizerPerspective.Stages;

[Authorize]
[ApiController]
[Route("/tournaments/stages/teams")]
public class TournamentStageTeamsController(ISender sender) : ControllerBase {
    [HttpPost("add-team")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddTeam([FromBody] AddTeamForStage.Request request, CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
    
    [HttpPost("move-team-to-other-group")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> MoveTeamToOtherGroup([FromBody] MoveTeamToOtherGroupInStage.Request request, CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
    
    [HttpPost("distribute-qualified-teams-randomly")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DistributeQualifiedTeamsRandomlyInGroupStage(
        [FromBody] DistributeQualifiedTeamsRandomlyInGroupStage.Request request, 
        CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
    
    [HttpPost("distribute-teams-for-groups")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DistributeTeamsForGroups(
        [FromBody] DistributeTeamsForGroups.Request request, 
        CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
    
    [HttpPost("distribute-teams-randomly")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DistributeTeamsRandomlyInGroupStage(
        [FromBody] DistributeTeamsRandomlyInGroupStage.Request request, 
        CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
    
    [HttpPost("remove-team")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RemoveTeam([FromBody] RemoveTeamFromStage.Request request, CancellationToken token) {
        await sender.Send(request, token);
        return NoContent();
    }
}