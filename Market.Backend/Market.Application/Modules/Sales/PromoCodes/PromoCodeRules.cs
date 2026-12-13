using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.PromoCodes;

/// <summary>
/// The rules that are checked when a promo code is USED (by the buyer on an order). The order (next issues) calls
/// <see cref="GetUsableAsync"/> and then increases UsedCount in the same transaction as the order.
/// </summary>
public static class PromoCodeRules
{
    /// <summary>
    /// Codes are stored in upper case, so the buyer can type them in any case.
    /// </summary>
    public static string Normalize(string code) => code.Trim().ToUpperInvariant();

    /// <summary>
    /// Returns the code if the buyer may use it for this event right now, otherwise 404 (no such code) or 409 (with the reason).
    /// </summary>
    public static async Task<PromoCodeEntity> GetUsableAsync(
        IAppDbContext ctx, string code, int eventId, DateTime nowUtc, CancellationToken ct)
    {
        var normalized = Normalize(code);

        var promo = await ctx.PromoCodes.FirstOrDefaultAsync(p => p.Code == normalized, ct)
            ?? throw new MarketNotFoundException("Promo kod ne postoji.");

        if (!promo.IsActive)
            throw new MarketConflictException("Promo kod nije aktivan.");

        if (promo.ValidFromUtc is { } from && nowUtc < from)
            throw new MarketConflictException("Promo kod jo\u0161 ne va\u017ei.");

        // "Valid to" is the last valid DAY, so the code works until the end of that day.
        if (promo.ValidToUtc is { } to && nowUtc >= to.Date.AddDays(1))
            throw new MarketConflictException("Promo kod je istekao.");

        if (promo.MaxUses is { } max && promo.UsedCount >= max)
            throw new MarketConflictException("Promo kod je ve\u0107 iskori\u0161ten.");

        if (promo.EventId is { } promoEventId && promoEventId != eventId)
            throw new MarketConflictException("Promo kod ne va\u017ei za ovaj doga\u0111aj.");

        // A code of an organizer works only for events of the same organizer.
        if (promo.OrganizerId is { } organizerId)
        {
            bool sameOrganizer = await ctx.Events
                .AsNoTracking()
                .AnyAsync(e => e.Id == eventId && e.OrganizerId == organizerId, ct);

            if (!sameOrganizer)
                throw new MarketConflictException("Promo kod ne va\u017ei za ovaj doga\u0111aj.");
        }

        return promo;
    }
}