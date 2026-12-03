using Market.Application.Modules.Catalog.Events;

namespace Market.Application.Modules.Catalog.EventPrices.Queries.List;

public sealed class ListEventPricesQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListEventPricesQuery, List<EventPriceItemDto>>
{
    public async Task<List<EventPriceItemDto>> Handle(ListEventPricesQuery request, CancellationToken ct)
    {
        int organizerId = await EventOwnership.GetOrganizerIdAsync(ctx, currentUser, ct);
        var ev = await EventOwnership.GetOwnedEventAsync(ctx, request.EventId, organizerId, ct);

        // The seat categories come from the seats of the venue: only they can be priced for this event.
        var categories = await ctx.Seats
            .AsNoTracking()
            .Where(s => s.Sector.VenueId == ev.VenueId)
            .GroupBy(s => new { s.SeatCategoryId, s.SeatCategory.Name, s.SeatCategory.ColorHex })
            .Select(g => new { g.Key.SeatCategoryId, g.Key.Name, g.Key.ColorHex, SeatCount = g.Count() })
            .OrderBy(x => x.Name)
            .ToListAsync(ct);

        var prices = await ctx.EventPrices
            .AsNoTracking()
            .Where(p => p.EventId == ev.Id)
            .ToDictionaryAsync(p => p.SeatCategoryId, p => p.Price, ct);

        return categories
            .Select(c => new EventPriceItemDto
            {
                SeatCategoryId = c.SeatCategoryId,
                SeatCategoryName = c.Name,
                ColorHex = c.ColorHex,
                SeatCount = c.SeatCount,
                Price = prices.TryGetValue(c.SeatCategoryId, out var price) ? price : null
            })
            .ToList();
    }
}