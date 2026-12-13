using Market.Domain.Common;
using Market.Domain.Entities.Catalog;

namespace Market.Domain.Entities.Sales;

/// <summary>
/// One sold seat of a ticket order, with the price in KM at the moment of the payment.
/// EventId is repeated on purpose: a unique index (event, seat) over the active rows lets the database itself
/// guarantee that a seat is sold only once.
/// </summary>
public class OrderSeatEntity : BaseEntity
{
    public int OrderId { get; set; }
    public OrderEntity Order { get; set; } = null!;

    public int EventId { get; set; }
    public EventEntity Event { get; set; } = null!;

    public int SeatId { get; set; }
    public SeatEntity Seat { get; set; } = null!;

    /// <summary>
    /// Price of the seat in KM (before the promo discount).
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// True while the seat is sold. A refund sets it to false, so the seat can be sold again.
    /// </summary>
    public bool IsActive { get; set; } = true;
}