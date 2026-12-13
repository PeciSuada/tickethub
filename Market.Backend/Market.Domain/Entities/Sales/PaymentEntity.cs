using Market.Domain.Common;

namespace Market.Domain.Entities.Sales;

/// <summary>
/// A payment of an order: what was really charged, in which currency and with which exchange rate.
/// The values are copied and never recalculated, so an old payment keeps its amount when the rates change.
/// </summary>
public class PaymentEntity : BaseEntity
{
    public int OrderId { get; set; }
    public OrderEntity Order { get; set; } = null!;

    public PaymentStatus Status { get; set; } = PaymentStatus.Succeeded;

    /// <summary>
    /// Currency of the payment (e.g. EUR).
    /// </summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>
    /// Amount charged in <see cref="Currency" />.
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// The same amount in the base currency (KM).
    /// </summary>
    public decimal AmountBase { get; set; }

    /// <summary>
    /// How many KM one unit of the currency was worth at the payment (1 for KM).
    /// </summary>
    public decimal ExchangeRateToBase { get; set; }

    /// <summary>
    /// Since when the applied rate is valid (UTC).
    /// </summary>
    public DateTime RateDateUtc { get; set; }

    /// <summary>
    /// Id of the transaction at the payment provider (needed for a refund).
    /// </summary>
    public string ProviderReference { get; set; } = string.Empty;

    /// <summary>
    /// Last four digits of the card. The full number is never stored. (optional)
    /// </summary>
    public string? CardLast4 { get; set; }

    public DateTime PaidAtUtc { get; set; }

    /// <summary>
    /// When the payment was refunded (UTC). (optional)
    /// </summary>
    public DateTime? RefundedAtUtc { get; set; }

    /// <summary>
    /// Refunded amount in <see cref="Currency" />. (optional)
    /// </summary>
    public decimal? RefundedAmount { get; set; }

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int CurrencyLength = 3;
        public const int ProviderReferenceMaxLength = 50;
        public const int CardLast4Length = 4;
    }
}