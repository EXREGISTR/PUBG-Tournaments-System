using Application.Tournaments;
using Application.Tournaments.UseCases.Commands;
using JwtAuth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Tournaments.OrganizerPerspective;

[Authorize(Roles = $"{nameof(UserRole.Superuser)}, {nameof(UserRole.Admin)}")]
[ApiController]
[Route("tournaments/manual-state-manipulations")]
public class TournamentsManualStateController(ISender sender, ITournamentsScheduler scheduler) : ControllerBase {
    [HttpPost("open-registration")]
    public async Task<IActionResult> OpenRegistration(
        [FromBody] OpenRegistration.Request request, 
        CancellationToken token) {
        await sender.Send(request, token);
        await scheduler.DeleteOpenRegistrationJob(request.TournamentId, token);
        return NoContent();
    }
    
    [HttpPost("close-registration")]
    public async Task<IActionResult> CloseRegistration(
        [FromBody] CloseRegistration.Request request, 
        CancellationToken token) {
        await sender.Send(request, token);
        await scheduler.DeleteClosingRegistrationJob(request.TournamentId, token);
        return NoContent();
    }
    
    [HttpPost("start-tournament")]
    public async Task<IActionResult> StartTournament(
        [FromBody] Start.Request request, 
        CancellationToken token) {
        await sender.Send(request, token);
        await scheduler.DeleteStartingTournamentJob(request.TournamentId, token);
        return NoContent();
    }
    
    [HttpPost("complete-tournament")]
    public async Task<IActionResult> CompleteTournament(
        [FromBody] Complete.Request request, 
        CancellationToken token) {
        await sender.Send(request, token);
        await scheduler.DeleteCompletingTournamentJob(request.TournamentId, token);
        return NoContent();
    }
}