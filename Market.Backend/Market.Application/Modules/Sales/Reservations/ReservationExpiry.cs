using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Reservations;

/// <summary>
/// Releases the seats of reservations whose time has run out.
/// Called before every new reservation (so an expired hold never blocks a seat), and the background job of the
/// next issue calls it for all events from time to time.
/// </summary>
public static class ReservationExpiry
{
    /// <summary>
    /// Marks the expired active reservations as Expired and frees their seats.
    /// eventId = null means all events. Returns how many reservations were released.
    /// </summary>
    public static async Task<int> ReleaseExpiredAsync(
        IAppDbContext ctx, DateTime nowUtc, int? eventId, CancellationToken ct)
    {
        var expired = await ctx.Reservations
            .Include(r => r.Seats)
            .Where(r => r.Status == ReservationStatus.Active
                && r.ExpiresAtUtc <= nowUtc
                && (eventId == null || r.EventId == eventId))
            .ToListAsync(ct);

        if (expired.Count == 0)
            return 0;

        foreach (var reservation in expired)
        {
            reservation.Status = ReservationStatus.Expired;
            foreach (var seat in reservation.Seats)
                seat.IsActive = false;
        }

        await ctx.SaveChangesAsync(ct);
        return expired.Count;
    }
}