using DelArtHub.Services.LevelOfTrainings.Dtos;

namespace DelArtHub.Services.LevelOfTrainings;

public interface ILevelOfTrainingService
{
    Task<IReadOnlyList<LevelOfTrainingDto>> GetLevelsOfTrainingAsync(
        CancellationToken cancellationToken = default);
}
