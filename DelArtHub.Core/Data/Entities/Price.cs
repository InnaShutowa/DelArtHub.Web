namespace DelArtHub.Core.Data.Entities;

public class Price
{
    public long Id { get; set; }
    public string? Name { get; set; }
    public string? NameCleared { get; set; }
    public long PriceValue { get; set; }
    public bool IsIndividual { get; set; } = false;
}
