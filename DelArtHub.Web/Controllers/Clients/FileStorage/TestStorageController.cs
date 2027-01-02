using DelArtHub.Common.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DelArtHub.Web.Controllers.Clients.FileStorage;

[ApiController]
[Route("api/[controller]")]
public sealed class TestStorageController(IFileStorageService fileStorageService) : ControllerBase
{
    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<string>> UploadAsync(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file.Length == 0)
        {
            return BadRequest("Файл пуст.");
        }

        var objectKey = $"test/{Guid.NewGuid():N}{Path.GetExtension(file.FileName)}";
        var contentType = string.IsNullOrWhiteSpace(file.ContentType)
            ? "application/octet-stream"
            : file.ContentType;

        await using var stream = file.OpenReadStream();
        await fileStorageService.UploadAsync(objectKey, stream, contentType, cancellationToken);

        return Ok(objectKey);
    }
}
