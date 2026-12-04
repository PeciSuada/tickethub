namespace Market.Application.Modules.Catalog.Events;

/// <summary>
/// Which seats of an event cannot be bought any more.
/// There are no reservations or tickets yet, so nothing is taken. The reservation issue fills this in
/// (seats with an active reservation or a sold ticket), and the details query already uses it.
/// </summary>
internal static class SeatAvailability
{
    public static Task<HashSet<int>> GetTakenSeatIdsAsync(IAppDbContext ctx, int eventId, CancellationToken ct)
    {
        return Task.FromResult(new HashSet<int>());
    }
}