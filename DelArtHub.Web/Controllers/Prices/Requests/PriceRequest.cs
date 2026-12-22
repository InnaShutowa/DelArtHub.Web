using DelArtHub.Services.Prices.Filters;

namespace DelArtHub.Web.Controllers.Prices.Requests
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
