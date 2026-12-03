namespace Market.Application.Modules.Catalog.EventPrices.Queries.List;

public sealed class EventPriceItemDto
{
    public required int SeatCategoryId { get; init; }
    public required string SeatCategoryName { get; init; }
    public required string ColorHex { get; init; }

    /// <summary>
    /// Number of seats of this category in the venue of the event.
    /// </summary>
    public required int SeatCount { get; init; }

    /// <summary>
    /// Price in KM, or null while the organizer has not set it.
    /// </summary>
    public decimal? Price { get; init; }
}