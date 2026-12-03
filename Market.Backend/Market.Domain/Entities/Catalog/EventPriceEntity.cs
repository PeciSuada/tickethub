using Market.Domain.Common;

namespace Market.Domain.Entities.Catalog;

/// <summary>
/// Price of one seat category for one event (the price list of the event).
/// Seats belong to a seat category, so the price of a seat is the price of its category for the event.
/// The price is stored in the base currency (KM); other currencies are calculated later with the exchange rate.
/// </summary>
public class EventPriceEntity : BaseEntity
{
    public int EventId { get; set; }
    public EventEntity Event { get; set; } = null!;

    public int SeatCategoryId { get; set; }
    public SeatCategoryEntity SeatCategory { get; set; } = null!;

    /// <summary>
    /// Price of one seat in KM (two decimals, greater than zero).
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const decimal MaxPrice = 100000m;
    }
}