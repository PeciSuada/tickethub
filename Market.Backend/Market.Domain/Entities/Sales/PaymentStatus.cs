namespace Market.Domain.Entities.Sales;

/// <summary>
/// State of a payment.
/// </summary>
public enum PaymentStatus
{
    /// <summary>The money was charged.</summary>
    Succeeded = 1,

    /// <summary>The money was given back (refund).</summary>
    Refunded = 2
}