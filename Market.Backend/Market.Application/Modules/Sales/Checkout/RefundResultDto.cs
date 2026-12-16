namespace Market.Application.Modules.Sales.Checkout;

public sealed class RefundResultDto
{
    public required int OrderId { get; init; }
    public required string ReferenceNumber { get; init; }

    /// <summary>Currency of the payment (the money is returned in it).</summary>
    public required string Currency { get; init; }

    /// <summary>Refunded amount in <see cref="Currency" />.</summary>
    public required decimal RefundedAmount { get; init; }

    /// <summary>The same amount in KM.</summary>
    public required decimal RefundedBase { get; init; }

    /// <summary>The rate that was saved at the payment.</summary>
    public required decimal RateToBase { get; init; }
    public required DateTime RefundedAtUtc { get; init; }
}