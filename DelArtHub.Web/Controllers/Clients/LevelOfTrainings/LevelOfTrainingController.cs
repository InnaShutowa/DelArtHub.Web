using DelArtHub.Services.Clients.LevelOfTrainings;
using DelArtHub.Services.Clients.LevelOfTrainings.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace DelArtHub.Web.Controllers.Clients.LevelOfTrainings;

[ApiController]
[Route("api/[controller]")]
public sealed class LevelOfTrainingController(ILevelOfTrainingService levelOfTrainingService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<LevelOfTrainingDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LevelOfTrainingDto>>> GetLevelsOfTraining(
        CancellationToken cancellationToken)
    {
        var levels = await levelOfTrainingService.GetLevelsOfTrainingAsync(cancellationToken);
        return Ok(levels);
    }
}
