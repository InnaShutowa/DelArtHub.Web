using DelArtHub.Services.Clients.Prices;
using DelArtHub.Services.Clients.Prices.Dtos;
using DelArtHub.Services.Clients.Prices.Filters;
using Microsoft.AspNetCore.Mvc;

namespace DelArtHub.Web.Controllers.Clients.Prices;

[ApiController]
[Route("api/[controller]")]
public sealed class PriceController(IPriceService priceService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PriceDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PriceDto>>> GetPrices(
        [FromQuery] PriceFilter filter,
        CancellationToken cancellationToken)
    {
        var prices = await priceService.GetPricesAsync(filter, cancellationToken);
        return Ok(prices);
    }
}
