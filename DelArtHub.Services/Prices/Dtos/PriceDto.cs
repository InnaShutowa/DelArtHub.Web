namespace DelArtHub.Services.Prices.Dtos;

public sealed record PriceDto(
    long Id,
    string? Name,
    long PriceValue,
    bool IsIndividual);
