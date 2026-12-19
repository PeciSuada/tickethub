using Market.Application.Common;
using Market.Application.Modules.Sales.Checkout;
using Market.Domain.Entities.Sales;

namespace Market.Tests.RefundTests.UnitTests;

/// <summary>
/// Rules of a refund as pure functions: no database, no web server, so the tests are fast and exact.
/// </summary>
public class RefundUnitTests
{
    private static DateTime Utc(string value) =>
        DateTime.SpecifyKind(DateTime.Parse(value, System.Globalization.CultureInfo.InvariantCulture), DateTimeKind.Utc);

    /// <summary>
    /// The buyer paid 25.50 EUR when 1 EUR was worth 1.95583 KM (= 49.87 KM). Today the rate is different (2.10),
    /// but the refund must be exactly what was charged: 25.50 EUR and the SAVED rate, never the current one.
    /// </summary>
    [Fact]
    public void GetRefund_ReturnsTheChargedAmountWithTheSavedRate()
    {
        var payment = new PaymentEntity
        {
            Currency = "EUR",
            Amount = 25.50m,
            AmountBase = 49.87m,
            ExchangeRateToBase = 1.95583m
        };

        decimal currentRate = 2.10m; // the rate changed after the payment; the rule has no way to use it
        var refund = RefundRules.GetRefund(payment);

        Assert.Equal("EUR", refund.Currency);
        Assert.Equal(25.50m, refund.Amount);
        Assert.Equal(49.87m, refund.AmountBase);
        Assert.Equal(1.95583m, refund.RateToBase);
        Assert.NotEqual(currentRate, refund.RateToBase);
    }

    [Fact]
    public void GetRefund_ForAPaymentInKm_UsesRateOne()
    {
        var payment = new PaymentEntity
        {
            Currency = "KM",
            Amount = 40m,
            AmountBase = 40m,
            ExchangeRateToBase = 1m
        };

        var refund = RefundRules.GetRefund(payment);

        Assert.Equal("KM", refund.Currency);
        Assert.Equal(40m, refund.Amount);
        Assert.Equal(refund.Amount, refund.AmountBase);
        Assert.Equal(1m, refund.RateToBase);
    }

    /// <summary>
    /// The event starts on 20.12.2026 20:00 and the deadline is 7 days: a refund is possible until 13.12.2026 20:00 (included).
    /// </summary>
    [Theory]
    [InlineData("2026-12-01T10:00:00", true)]  // long before
    [InlineData("2026-12-13T19:59:59", true)]  // one second before the limit
    [InlineData("2026-12-13T20:00:00", true)]  // exactly on the limit
    [InlineData("2026-12-13T20:00:01", false)] // one second after the limit
    [InlineData("2026-12-19T09:00:00", false)] // the day before the event
    public void IsWithinDeadline_FollowsTheNumberOfDaysBeforeTheEvent(string now, bool expected)
    {
        var startsAt = Utc("2026-12-20T20:00:00");

        bool result = RefundRules.IsWithinDeadline(startsAt, Utc(now), deadlineDays: 7);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void IsWithinDeadline_WithDeadlineZero_AllowsARefundUntilTheStart()
    {
        var startsAt = Utc("2026-12-20T20:00:00");

        Assert.True(RefundRules.IsWithinDeadline(startsAt, Utc("2026-12-20T19:59:00"), deadlineDays: 0));
        Assert.False(RefundRules.IsWithinDeadline(startsAt, Utc("2026-12-20T20:01:00"), deadlineDays: 0));
    }

    /// <summary>
    /// Numbers in user texts (for example "The rate has changed. The new amount is ...") use the Bosnian format.
    /// </summary>
    [Theory]
    [InlineData("1234.56", "1.234,56")]
    [InlineData("2.86", "2,86")]
    [InlineData("0", "0,00")]
    [InlineData("1000000", "1.000.000,00")]
    public void RegionalFormat_Number_UsesDecimalCommaAndDotForThousands(string value, string expected)
    {
        decimal number = decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture);

        Assert.Equal(expected, RegionalFormat.Number(number));
    }
}