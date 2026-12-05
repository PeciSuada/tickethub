using Market.Domain.Common;
using Market.Domain.Entities.Catalog;

namespace Market.Domain.Entities.Sales;

/// <summary>
/// One seat held by a reservation, with the price at the moment of the reservation.
/// EventId is repeated here on purpose: the database can then guarantee with a unique index
/// that a seat of an event is held by only ONE active reservation.
/// </summary>
public class ReservationSeatEntity : BaseEntity
{
    public int ReservationId { get; set; }
    public ReservationEntity Reservation { get; set; } = null!;

    public int EventId { get; set; }
    public EventEntity Event { get; set; } = null!;

    public int SeatId { get; set; }
    public SeatEntity Seat { get; set; } = null!;

    /// <summary>
    /// Price of the seat in KM from the price list of the event, copied when the seat is reserved.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// True while the seat is held. Set to false when the reservation is cancelled or expires,
    /// so the unique index (event, seat) only covers held seats.
    /// </summary>
    public bool IsActive { get; set; } = true;
}