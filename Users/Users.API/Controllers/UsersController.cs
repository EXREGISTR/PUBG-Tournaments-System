using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Users.API.Entities;

namespace Users.API.Controllers;

[ApiController]
[Route("users")]
public class UsersController(UserManager<ApplicationUser> service) : ControllerBase {
    [HttpGet("exists")]
    public async Task<IActionResult> Exists([FromQuery] Guid userId, CancellationToken token) {
        var exists = await service.Users.AnyAsync(x => x.Id == userId, token);
        
        return Ok(exists);
    }
    
    [HttpGet("{userId:guid}/username")]
    public async Task<IActionResult> GetUsername(Guid userId, CancellationToken token) {
        var username = await service.Users
            .Where(x => x.Id == userId)
            .Select(x => x.UserName)
            .FirstOrDefaultAsync(token);

        if (username == null) {
            return NotFound();
        }
        
        return Ok(username);
    }
}