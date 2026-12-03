using Market.Application.Modules.Organizers;

namespace Market.Application.Modules.Catalog.Events;

/// <summary>
/// Owner scoping. The organizer is ALWAYS taken from the access token (never from the request),
/// and an event is found only together with the organizer id, so somebody else's event looks like a missing one (404).
/// </summary>
internal static class EventOwnership
{
    public static async Task<int> GetOrganizerIdAsync(
        IAppDbContext ctx, IAppCurrentUser currentUser, CancellationToken ct)
    {
        int userId = currentUser.UserId
            ?? throw new InvalidOperationException("Korisnik nije prijavljen.");

        var organizer = await OrganizerProfileProvider.GetOrCreateAsync(ctx, userId, ct);
        return organizer.Id;
    }

    /// <summary>
    /// The tracked event of the organizer, or MarketNotFoundException.
    /// </summary>
    public static async Task<EventEntity> GetOwnedEventAsync(
        IAppDbContext ctx, int eventId, int organizerId, CancellationToken ct)
    {
        var entity = await ctx.Events
            .FirstOrDefaultAsync(x => x.Id == eventId && x.OrganizerId == organizerId, ct);

        if (entity is null)
            throw new MarketNotFoundException($"Doga\u0111aj (ID={eventId}) nije prona\u0111en.");

        return entity;
    }
}