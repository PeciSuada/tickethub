using Market.Application.Modules.Sales.PromoCodes;
using Market.Application.Modules.Sales.Reservations;
using Market.Application.Modules.Settings;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Checkout;

/// <summary>
/// The result of the price calculation. Promo is the tracked promo code entity (null = no code).
/// </summary>
internal sealed record CheckoutPricing(
    decimal SubtotalBase,
    int DiscountPercent,
    decimal DiscountBase,
    decimal TotalBase,
    string BaseCurrency,
    string Currency,
    decimal Amount,
    decimal RateToBase,
    DateTime RateDateUtc,
    PromoCodeEntity? Promo);

/// <summary>
/// Loads the reservation that can be paid and calculates the price. The preview and the payment use the same code,
/// so the buyer pays exactly what the preview showed (with the rate valid at that moment).
/// </summary>
internal static class CheckoutCalculator
{
    /// <summary>
    /// The own reservation that is active and not expired, with its seats. Otherwise 404 / 409.
    /// </summary>
    public static async Task<ReservationEntity> LoadPayableAsync(
        IAppDbContext ctx, int reservationId, int userId, DateTime nowUtc, CancellationToken ct)
    {
        // Found by id AND buyer: somebody else's reservation is "not found".
        var reservation = await ctx.Reservations
            .Include(r => r.Seats)
            .FirstOrDefaultAsync(r => r.Id == reservationId && r.MarketUserId == userId, ct)
            ?? throw new MarketNotFoundException($"Rezervacija (ID={reservationId}) nije prona\u0111ena.");

        if (reservation.Status != ReservationStatus.Active)
            throw new MarketConflictException("Rezervacija nije aktivna (otkazana je, istekla ili je ve\u0107 pla\u0107ena).");

        if (reservation.ExpiresAtUtc <= nowUtc)
        {
            // an expired reservation cannot be paid; free its seats
            await ReservationExpiry.ReleaseExpiredAsync(ctx, nowUtc, reservation.EventId, ct);
            throw new MarketConflictException("Rezervacija je istekla. Sjedi\u0161ta su oslobo\u0111ena, rezervi\u0161ite ih ponovo.");
        }

        return reservation;
    }

    public static async Task<CheckoutPricing> CalculateAsync(
        IAppDbContext ctx,
        ICurrencyConverter converter,
        ReservationEntity reservation,
        string? promoCode,
        string? currency,
        DateTime nowUtc,
        CancellationToken ct)
    {
        var settings = await AppSettingsReader.GetAsync(ctx, ct);
        var baseCurrency = settings.BaseCurrency.Trim().ToUpperInvariant();

        decimal subtotal = reservation.Seats.Sum(s => s.Price);

        // Promo code: the same rules as GET /PromoCodes/check (dates, max uses, event, organizer).
        PromoCodeEntity? promo = null;
        int percent = 0;
        decimal discount = 0m;
        if (!string.IsNullOrWhiteSpace(promoCode))
        {
            promo = await PromoCodeRules.GetUsableAsync(ctx, promoCode, reservation.EventId, nowUtc, ct);
            percent = promo.DiscountPercent;
            discount = Math.Round(subtotal * percent / 100m, 2, MidpointRounding.AwayFromZero);
        }

        decimal totalBase = subtotal - discount;

        // Empty currency = the base currency (KM).
        var target = string.IsNullOrWhiteSpace(currency) ? baseCurrency : currency.Trim().ToUpperInvariant();

        if (target == baseCurrency)
        {
            return new CheckoutPricing(subtotal, percent, discount, totalBase, baseCurrency,
                baseCurrency, totalBase, 1m, nowUtc, promo);
        }

        // The rate valid NOW is used (and stored with the payment).
        var converted = await converter.ConvertAsync(totalBase, baseCurrency, target, nowUtc, ct);

        return new CheckoutPricing(subtotal, percent, discount, totalBase, baseCurrency,
            converted.To, converted.ConvertedAmount, converted.ToRateToBase, converted.RateDateUtc, promo);
    }
}