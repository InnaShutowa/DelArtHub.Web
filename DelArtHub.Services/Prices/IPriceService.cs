using DelArtHub.Services.Prices.Dtos;
using DelArtHub.Services.Prices.Filters;

namespace DelArtHub.Services.Prices;

public interface IPriceService
{
    Task<List<PriceDto>> GetPricesAsync(
        PriceFilter filter,
        CancellationToken cancellationToken = default);
}
