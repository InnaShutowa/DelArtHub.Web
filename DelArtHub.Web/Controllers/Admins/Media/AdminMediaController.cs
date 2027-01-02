using DelArtHub.Services.Admins.Media;
using DelArtHub.Services.Admins.Media.Dtos;
using DelArtHub.Web.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace DelArtHub.Web.Controllers.Admins.Media;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = AdminIdentity.Policy)]
[EnableCors(AdminIdentity.Policy)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public sealed class AdminMediaController(IAdminMediaService mediaService) : ControllerBase
{
    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Guid>> UploadAsync(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file.Length == 0)
        {
            return BadRequest("Файл пуст.");
        }

        var fileName = Path.GetFileName(file.FileName.Replace('\\', '/'));
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return BadRequest("Не указано имя файла.");
        }

        var contentType = string.IsNullOrWhiteSpace(file.ContentType)
            ? "application/octet-stream"
            : file.ContentType;

        await using var stream = file.OpenReadStream();
        var id = await mediaService.UploadAsync(stream, fileName, contentType, file.Length, cancellationToken);
        return Ok(id);
    }

    [HttpPost("attach")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AttachAsync(
        [FromBody] IReadOnlyList<MediaAttachmentDto> attachments,
        CancellationToken cancellationToken)
    {
        if (attachments.Count == 0)
        {
            return BadRequest("Список привязок пуст.");
        }

        for (var i = 0; i < attachments.Count; i++)
        {
            var item = attachments[i];
            if (item is null || item.Id == Guid.Empty || !Enum.IsDefined(item.Type))
            {
                return BadRequest($"Элемент [{i}] должен содержать идентификатор файла и допустимый тип привязки.");
            }
        }

        var attached = await mediaService.AttachAsync(attachments, cancellationToken);
        return attached ? NoContent() : NotFound();
    }
}
