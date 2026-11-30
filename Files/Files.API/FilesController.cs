using Files.API.Minio;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Files.API;

[ApiController]
[Route("files")]
public class FilesController(MinioStorage storage) : ControllerBase {
    [Authorize]
    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file) {
        if (file.Length == 0) {
            return BadRequest("File is not choisen");
        }

        var objectName = await storage.Upload(file);

        var url = $"{Request.Scheme}://{Request.Host}/files/{objectName}";
    
        return Ok(new { Url = url });
    }

    [HttpGet("{objectName}")]
    public async Task<IActionResult> Get(string objectName) {
        var result = await storage.Download(objectName);
    
        if (result == null) {
            return NotFound("File not found");
        }

        return File(result.Value.Stream, result.Value.ContentType, enableRangeProcessing: true);
    }
}