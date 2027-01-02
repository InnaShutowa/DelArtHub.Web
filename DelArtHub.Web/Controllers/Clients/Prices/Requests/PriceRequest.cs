using DelArtHub.Services.Clients.Prices.Filters;

namespace DelArtHub.Web.Controllers.Clients.Prices.Requests
{
    public class PriceRequest
    {
        public bool? IsIndividual { get; init; }
        public PriceFilter ToFilter() => new()
        {
            IsIndividual = IsIndividual
        };
    }
}
