namespace Market.Application.Modules.Catalog.Events;

/// <summary>
/// Which seats of an event cannot be bought any more: seats held by an active reservation that has not expired
/// and seats that are already sold (active seats of paid orders). An expired reservation does not count even if
/// the release job has not marked it yet, so the seat map is always correct.
/// </summary>
internal static class SeatAvailability
{
    public static async Task<HashSet<int>> GetTakenSeatIdsAsync(IAppDbContext ctx, int eventId, CancellationToken ct)
    {
        var nowUtc = DateTime.UtcNow;

        var held = await ctx.ReservationSeats
            .AsNoTracking()
            .Where(x => x.EventId == eventId && x.IsActive && x.Reservation.ExpiresAtUtc > nowUtc)
            .Select(x => x.SeatId)
            .ToListAsync(ct);

        var sold = await ctx.OrderSeats
            .AsNoTracking()
            .Where(x => x.EventId == eventId && x.IsActive)
            .Select(x => x.SeatId)
            .ToListAsync(ct);

        return held.Concat(sold).ToHashSet();
    }
}