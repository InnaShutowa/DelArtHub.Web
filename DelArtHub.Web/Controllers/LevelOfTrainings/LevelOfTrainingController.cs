using DelArtHub.Services.LevelOfTrainings;
using DelArtHub.Services.LevelOfTrainings.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace DelArtHub.Web.Controllers.LevelOfTrainings;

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
