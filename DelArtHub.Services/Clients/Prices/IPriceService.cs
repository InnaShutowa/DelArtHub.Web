using DelArtHub.Services.Clients.Prices.Dtos;
using DelArtHub.Services.Clients.Prices.Filters;

namespace DelArtHub.Services.Clients.Prices;

public interface IPriceService
{
    Task<List<PriceDto>> GetPricesAsync(
        PriceFilter filter,
        CancellationToken cancellationToken = default);
}
