namespace Market.Application.Abstractions;

/// <summary>
/// The payment provider. The application talks only to this interface, so the fake implementation
/// can be replaced with a real provider (card processor) without changing the order logic.
/// </summary>
public interface IPaymentGateway
{
    /// <summary>
    /// Charges the card. A declined card is a normal result (Success = false), not an exception.
    /// </summary>
    Task<PaymentGatewayResult> ChargeAsync(PaymentGatewayCharge charge, CancellationToken ct = default);

    /// <summary>
    /// Gives the money of a successful charge back.
    /// </summary>
    Task RefundAsync(string transactionId, decimal amount, string currency, CancellationToken ct = default);
}

/// <param name="Amount">Amount in <paramref name="Currency" />.</param>
/// <param name="Currency">Currency code, e.g. EUR.</param>
/// <param name="Reference">Our reference (order number).</param>
/// <param name="CardNumber">Card number (digits). It is only passed to the provider and never stored.</param>
public sealed record PaymentGatewayCharge(decimal Amount, string Currency, string Reference, string CardNumber);

public sealed record PaymentGatewayResult(bool Success, string? TransactionId, string? FailureReason);