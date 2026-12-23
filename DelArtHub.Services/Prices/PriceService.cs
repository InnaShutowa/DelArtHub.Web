using DelArtHub.Core.Data;
using DelArtHub.Services.Prices.Dtos;
using DelArtHub.Services.Prices.Filters;
using Microsoft.EntityFrameworkCore;

namespace DelArtHub.Services.Prices;

public sealed class PriceService(DelArtHubDbContext dbContext) : IPriceService
{
    public async Task<List<PriceDto>> GetPricesAsync(
        PriceFilter filter,
        CancellationToken cancellationToken = default)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(filter);

            var query = dbContext.Prices.AsNoTracking();

            if (filter.IsIndividual.HasValue)
            {
                query = query.Where(price => price.IsIndividual == filter.IsIndividual.Value);
            }

            return await query
                .OrderBy(price => price.Id)
                .Select(price => new PriceDto(
                    price.Id,
                    price.NameCleared,
                    price.PriceValue,
                    price.IsIndividual))
                .ToListAsync(cancellationToken);
        }
        catch (TaskCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            // Запрос отменён клиентом — это ожидаемая ситуация.
            // Не логируем как ошибку.
            throw;
        }
        catch (Exception)
        {
            // Логируем ошибку и пробрасываем исключение дальше.
            throw;
        }
    }
}
