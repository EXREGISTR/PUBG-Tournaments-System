using Application.Maps;
using Application.Maps.DTOs;
using JwtAuth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Authorize(Roles = $"{nameof(UserRole.Admin)}, {nameof(UserRole.Superuser)}")]
[ApiController]
[Route("maps")]
public class MapsController(MapsService mapsService) : ControllerBase {
    [HttpPost]
    [ProducesResponseType<int>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateMap(
        [FromBody] MapEditModel request,
        CancellationToken token) {
        var mapId = await mapsService.Create(request, token);
        return Ok(mapId);
    }

    [HttpGet]
    [ProducesResponseType<MapView[]>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMaps(CancellationToken token) {
        var maps = await mapsService.GetActiveMaps(token);
        return Ok(maps);
    }
    
    [HttpPut("{mapId:int}")]
    [ProducesResponseType<int>(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EditMap(
        int mapId,
        [FromBody] MapEditModel request,
        CancellationToken token) {
        await mapsService.Edit(mapId, request, token);
        return NoContent();
    }

    [HttpPut("{mapId:int}/toggle-visibility")]
    [ProducesResponseType<int>(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ToggleMapVisibility(int mapId, CancellationToken token = default) {
        await mapsService.ToggleVisibility(mapId, token);
        return NoContent();
    }
}