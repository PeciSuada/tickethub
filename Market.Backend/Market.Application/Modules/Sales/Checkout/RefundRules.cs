using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Checkout;

/// <summary>
/// Rules of a refund as pure functions (no database), so they are easy to test.
/// </summary>
public static class RefundRules
{
    /// <summary>
    /// A refund is possible until <paramref name="deadlineDays" /> days before the start of the event.
    /// Example: the event starts on 20.12. 20:00 and the deadline is 7 days: a refund is possible until 13.12. 20:00.
    /// </summary>
    public static bool IsWithinDeadline(DateTime eventStartsAtUtc, DateTime nowUtc, int deadlineDays)
    {
        return nowUtc <= eventStartsAtUtc.AddDays(-deadlineDays);
    }

    /// <summary>
    /// What is given back: exactly what was charged, in the currency of the payment, with the rate that was SAVED at the
    /// payment. The current exchange rate is never used, so the buyer gets back the same amount he paid.
    /// </summary>
    public static (string Currency, decimal Amount, decimal AmountBase, decimal RateToBase) GetRefund(PaymentEntity payment)
    {
        return (payment.Currency, payment.Amount, payment.AmountBase, payment.ExchangeRateToBase);
    }
}