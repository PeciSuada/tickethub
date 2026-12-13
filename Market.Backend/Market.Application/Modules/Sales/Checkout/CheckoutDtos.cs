namespace Market.Application.Modules.Sales.Checkout;

/// <summary>
/// How much the buyer pays for a reservation: seats, promo discount, total in KM and the amount in the chosen currency.
/// </summary>
public sealed class CheckoutPreviewDto
{
    public required int ReservationId { get; init; }
    public required string BaseCurrency { get; init; }

    /// <summary>Sum of the seat prices in KM.</summary>
    public required decimal SubtotalBase { get; init; }

    /// <summary>The promo code that was applied (upper case), null when there is none.</summary>
    public required string? PromoCode { get; init; }
    public required int DiscountPercent { get; init; }

    /// <summary>Discount in KM.</summary>
    public required decimal DiscountBase { get; init; }

    /// <summary>Subtotal minus discount, in KM.</summary>
    public required decimal TotalBase { get; init; }

    /// <summary>Currency of the payment.</summary>
    public required string Currency { get; init; }

    /// <summary>Amount to pay in <see cref="Currency" />, rounded to its decimal places.</summary>
    public required decimal Amount { get; init; }

    /// <summary>How many KM one unit of the currency is worth (1 for KM).</summary>
    public required decimal RateToBase { get; init; }

    /// <summary>Since when the applied rate is valid (UTC).</summary>
    public required DateTime RateDateUtc { get; init; }
}

public sealed class PaymentResultDto
{
    public required int OrderId { get; init; }
    public required string ReferenceNumber { get; init; }
    public required string Currency { get; init; }
    public required decimal Amount { get; init; }
    public required decimal TotalBase { get; init; }
    public required decimal RateToBase { get; init; }
    public required DateTime PaidAtUtc { get; init; }
}