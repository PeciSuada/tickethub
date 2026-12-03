namespace Market.Application.Modules.Catalog.EventPrices.Commands.Set;

/// <summary>
/// Sets the price of a seat category for an own event (creates the price or changes the existing one).
/// </summary>
public sealed class SetEventPriceCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int EventId { get; set; }

    [JsonIgnore]
    public int SeatCategoryId { get; set; }

    /// <summary>
    /// Price of one seat in KM.
    /// </summary>
    public decimal Price { get; set; }
}