using Market.Application.Abstractions;

namespace Market.Infrastructure.Payments;

/// <summary>
/// FAKE payment provider for the project: no network, no money. It accepts every card, except the cards
/// whose number ends with 0002 (declined), so both outcomes can be tried. Replace it with a real provider in production.
/// </summary>
public sealed class FakePaymentGateway : IPaymentGateway
{
    public Task<PaymentGatewayResult> ChargeAsync(PaymentGatewayCharge charge, CancellationToken ct = default)
    {
        var digits = new string(charge.CardNumber.Where(char.IsDigit).ToArray());

        if (digits.EndsWith("0002", StringComparison.Ordinal))
            return Task.FromResult(new PaymentGatewayResult(false, null, "Kartica je odbijena."));

        var transactionId = "FAKE-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();
        return Task.FromResult(new PaymentGatewayResult(true, transactionId, null));
    }

    public Task RefundAsync(string transactionId, decimal amount, string currency, CancellationToken ct = default)
    {
        // nothing to do: no real money was moved
        return Task.CompletedTask;
    }
}