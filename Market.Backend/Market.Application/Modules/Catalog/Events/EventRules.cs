namespace Market.Application.Modules.Catalog.Events;

/// <summary>
/// Business rules shared by create and update (they need the database, so they cannot live in the validators).
/// </summary>
internal static class EventRules
{
    public static async Task EnsureCategoryUsableAsync(IAppDbContext ctx, int categoryId, CancellationToken ct)
    {
        var category = await ctx.EventCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == categoryId, ct);

        if (category is null)
            throw new MarketNotFoundException($"Kategorija doga\u0111aja (ID={categoryId}) nije prona\u0111ena.");

        if (!category.IsEnabled)
            throw new MarketConflictException($"Kategorija doga\u0111aja {category.Name} je onemogu\u0107ena.");
    }

    public static async Task EnsureVenueUsableAsync(IAppDbContext ctx, int venueId, CancellationToken ct)
    {
        var venue = await ctx.Venues
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == venueId, ct);

        if (venue is null)
            throw new MarketNotFoundException($"Dvorana (ID={venueId}) nije prona\u0111ena.");

        if (!venue.IsEnabled)
            throw new MarketConflictException($"Dvorana {venue.Name} je onemogu\u0107ena.");
    }

    /// <summary>
    /// One venue cannot host two events at the same time. Cancelled events do not block the venue.
    /// Two periods overlap when each one starts before the other one ends.
    /// </summary>
    public static async Task EnsureVenueFreeAsync(
        IAppDbContext ctx, int venueId, DateTime startsAtUtc, DateTime endsAtUtc, int excludeEventId, CancellationToken ct)
    {
        bool taken = await ctx.Events.AnyAsync(x =>
            x.VenueId == venueId
            && x.Id != excludeEventId
            && x.Status != EventStatus.Cancelled
            && x.StartsAtUtc < endsAtUtc
            && x.EndsAtUtc > startsAtUtc, ct);

        if (taken)
            throw new MarketConflictException("U odabranoj dvorani u tom terminu ve\u0107 postoji drugi doga\u0111aj.");
    }
}