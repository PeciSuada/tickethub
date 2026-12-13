using Market.Application.Modules.Catalog.Events;

using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.PromoCodes;

/// <summary>
/// Who may see and change which codes: the admin all of them, an organizer only his own.
/// The user always comes from the token, never from the request.
/// </summary>
internal static class PromoCodeScope
{
    /// <summary>
    /// null = admin (all codes), otherwise the id of the organizer (only his codes).
    /// </summary>
    public static async Task<int?> GetOrganizerScopeAsync(IAppDbContext ctx, IAppCurrentUser currentUser, CancellationToken ct)
    {
        if (currentUser.IsAdmin)
            return null;

        return await EventOwnership.GetOrganizerIdAsync(ctx, currentUser, ct);
    }

    /// <summary>
    /// The event of a code must exist; an organizer can choose only his own event (somebody else's is "not found").
    /// </summary>
    public static async Task EnsureEventAllowedAsync(IAppDbContext ctx, int? eventId, int? organizerScope, CancellationToken ct)
    {
        if (eventId is null)
            return;

        if (organizerScope is { } organizerId)
        {
            await EventOwnership.GetOwnedEventAsync(ctx, eventId.Value, organizerId, ct);
            return;
        }

        bool exists = await ctx.Events.AnyAsync(e => e.Id == eventId.Value, ct);
        if (!exists)
            throw new MarketNotFoundException($"Doga\u0111aj (ID={eventId}) nije prona\u0111en.");
    }

    /// <summary>
    /// Only the codes the user may see (admin: all).
    /// </summary>
    public static IQueryable<PromoCodeEntity> Visible(IQueryable<PromoCodeEntity> codes, int? organizerScope)
    {
        return organizerScope is { } organizerId
            ? codes.Where(x => x.OrganizerId == organizerId)
            : codes;
    }
}