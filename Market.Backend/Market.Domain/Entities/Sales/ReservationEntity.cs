using Market.Domain.Common;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Sales;

/// <summary>
/// A buyer holds seats of ONE event for a limited time while he pays.
/// The duration comes from the settings (Reservation.DurationMinutes).
/// </summary>
public class ReservationEntity : BaseEntity
{
    /// <summary>
    /// Foreign key to the buyer who holds the seats.
    /// </summary>
    public int MarketUserId { get; set; }

    /// <summary>
    /// The buyer who holds the seats.
    /// </summary>
    public MarketUserEntity MarketUser { get; set; } = null!;

    public int EventId { get; set; }
    public EventEntity Event { get; set; } = null!;

    /// <summary>
    /// The moment when the seats are released if the buyer did not pay (UTC).
    /// </summary>
    public DateTime ExpiresAtUtc { get; set; }

    public ReservationStatus Status { get; set; } = ReservationStatus.Active;

    /// <summary>
    /// The held seats.
    /// </summary>
    public List<ReservationSeatEntity> Seats { get; set; } = [];
}