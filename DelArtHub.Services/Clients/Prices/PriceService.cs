using DelArtHub.Data;
using DelArtHub.Services.Clients.Prices.Dtos;
using DelArtHub.Services.Clients.Prices.Filters;
using Microsoft.EntityFrameworkCore;

namespace DelArtHub.Services.Clients.Prices;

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
            // ������ ������ �������� � ��� ��������� ��������.
            // �� �������� ��� ������.
            throw;
        }
        catch (Exception)
        {
            // �������� ������ � ������������ ���������� ������.
            throw;
        }
    }
}
