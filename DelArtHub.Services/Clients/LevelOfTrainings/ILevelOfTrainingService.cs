using DelArtHub.Services.Clients.LevelOfTrainings.Dtos;

namespace DelArtHub.Services.Clients.LevelOfTrainings;

public interface ILevelOfTrainingService
{
    Task<IReadOnlyList<LevelOfTrainingDto>> GetLevelsOfTrainingAsync(
        CancellationToken cancellationToken = default);
}
