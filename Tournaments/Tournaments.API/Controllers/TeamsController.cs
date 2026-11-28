using Application.Teams;
using Application.Teams.DTOs;
using Domain.Teams.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Authorize]
[ApiController]
[Route("teams")]
public class TeamsController(TeamsService teamsService) : ControllerBase {
    [HttpPost]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] TeamEditModel request,
        CancellationToken token) {
        var teamId = await teamsService.Create(request, token);
        return CreatedAtAction(nameof(GetTeam), new { teamId }, teamId);
    }
    
    [HttpPut("{teamId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Edit(
        Guid teamId, 
        [FromBody] TeamEditModel request, 
        CancellationToken token) {
        await teamsService.Edit(teamId, request, token);
        return NoContent();
    }
    
    [HttpDelete("{teamId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid teamId, CancellationToken cancellationToken) {
        await teamsService.Delete(teamId, cancellationToken);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpGet("{teamId:guid}")]
    [ProducesResponseType<TeamView>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTeam(Guid teamId, CancellationToken token) {
        var team = await teamsService.GetTeam(teamId, token);
        
        return Ok(team);
    }
    
    [HttpPost("{teamId:guid}/invites")]
    [ProducesResponseType<TeamView>(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> InvitePeople(
        Guid teamId,
        [FromBody] InvitePeopleForTeamRequest request,
        CancellationToken token) {
        await teamsService.InvitePeople(teamId, request, token);
        return NoContent();
    }
    
    [HttpGet("invites/my")]
    [ProducesResponseType<InvitationForTeamView[]>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetInvitesForMe(CancellationToken token) {
        var invites = await teamsService.GetInvitesForMe(token);
        return Ok(invites);
    }
    
    [HttpGet("{teamId:guid}/invites")]
    [ProducesResponseType<InvitationForTeamView[]>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetInvites(Guid teamId, CancellationToken token) {
        var invites = await teamsService.GetInvites(teamId, token);
        return Ok(invites);
    }
    
    [HttpPost("{teamId:guid}/invites/accept")]
    [ProducesResponseType<TeamView>(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AcceptInvitation(
        Guid teamId, 
        [FromBody] TeamMemberEditModel editModel,
        CancellationToken token) {
        await teamsService.AcceptInvitation(teamId, editModel, token);
        return NoContent();
    }

    [HttpPut("{teamId:guid}/members/me")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EditMember(
        Guid teamId,
        [FromBody] TeamMemberEditModel editModel, 
        CancellationToken token = default) {
        await teamsService.EditMember(teamId, editModel, token);
        return NoContent();
    }
    
    [HttpPut("{teamId:guid}/members/{memberId:guid}/role")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangeRole(
        Guid teamId,
        Guid memberId,
        [FromBody] TeamMemberRole role, 
        CancellationToken token = default) {
        await teamsService.ChangeRole(teamId, memberId, role, token);
        return NoContent();
    }
    
    [HttpDelete("{teamId:guid}/members/{memberId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteMember(
        Guid teamId, Guid memberId,
        CancellationToken cancellationToken) {
        await teamsService.DeleteMember(teamId, memberId, cancellationToken);
        return NoContent();
    }
}