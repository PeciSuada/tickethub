using Market.Domain.Common;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Sales;

/// <summary>
/// Represents a customer order in the system.
/// </summary>
public class OrderEntity : BaseEntity
{
    /// <summary>
    /// Reference number (human-readable, e.g., ORD-20261019-1A2B3C4D).
    /// </summary>
    public required string ReferenceNumber { get; set; }

    /// <summary>
    /// ID of the user who placed the order.
    /// </summary>
    public required int MarketUserId { get; set; }

    /// <summary>
    /// Associated user entity. (optional)
    /// </summary>
    public MarketUserEntity? MarketUser { get; set; }

    /// <summary>
    /// Date when the order was placed (UTC).
    /// </summary>
    public required DateTime OrderedAtUtc { get; set; }

    /// <summary>
    /// Date when the order was paid (UTC). (optional)
    /// </summary>
    public DateTime? PaidAtUtc { get; set; }

    /// <summary>
    /// Current status of the order.
    /// </summary>
    public required OrderStatusType Status { get; set; }

    /// <summary>
    /// Total amount of the order in the default currency.
    /// </summary>
    public required decimal TotalAmount { get; set; }

    /// <summary>
    /// Additional notes for internal or customer use. (optional)
    /// </summary>
    public string? Note { get; set; }

    /// <summary>
    /// The reservation that was paid (ticket orders). Null for the old product orders. One order per reservation.
    /// </summary>
    public int? ReservationId { get; set; }
    public ReservationEntity? Reservation { get; set; }

    /// <summary>
    /// The event the tickets are for (ticket orders). (optional)
    /// </summary>
    public int? EventId { get; set; }
    public EventEntity? Event { get; set; }

    /// <summary>
    /// The promo code used for this order and the discount it gave (the percent is copied, a code can change later). (optional)
    /// </summary>
    public int? PromoCodeId { get; set; }
    public PromoCodeEntity? PromoCode { get; set; }
    public int? PromoDiscountPercent { get; set; }

    /// <summary>
    /// Discount in the base currency (KM). (optional)
    /// </summary>
    public decimal? PromoDiscountAmount { get; set; }

    /// <summary>
    /// Currency the buyer paid in (e.g. EUR, BAM). (optional)
    /// </summary>
    public string? Currency { get; set; }

    /// <summary>
    /// Amount paid in <see cref="Currency" />. TotalAmount stays in KM. (optional)
    /// </summary>
    public decimal? CurrencyAmount { get; set; }

    /// <summary>
    /// How many KM one unit of <see cref="Currency" /> was worth when the order was paid (1 for KM). A refund uses these stored values. (optional)
    /// </summary>
    public decimal? ExchangeRateToBase { get; set; }

    /// <summary>
    /// Since when the applied rate is valid (UTC). (optional)
    /// </summary>
    public DateTime? RateDateUtc { get; set; }

    /// <summary>
    /// The sold seats of a ticket order.
    /// </summary>
    public List<OrderSeatEntity> Seats { get; set; } = [];

    /// <summary>
    /// Payments of the order (a successful payment, later a refund marks it as refunded).
    /// </summary>
    public List<PaymentEntity> Payments { get; set; } = [];

    /// <summary>
    /// Tickets of the order, one per sold seat.
    /// </summary>
    public List<TicketEntity> Tickets { get; set; } = [];

    ///// <summary>
    ///// Collection of order items.
    /////
    ///// **Napomena za studente:**

    ///// </summary>
    public IReadOnlyCollection<OrderItemEntity> Items { get; set; } = new List<OrderItemEntity>();

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int ReferenceMaxLength = 30;
    }
}

