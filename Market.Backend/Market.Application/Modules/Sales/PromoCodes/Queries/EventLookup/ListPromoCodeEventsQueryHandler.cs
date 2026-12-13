namespace Market.Application.Modules.Sales.PromoCodes.Queries.EventLookup;

public sealed class ListPromoCodeEventsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListPromoCodeEventsQuery, List<PromoCodeEventLookupDto>>
{
    public async Task<List<PromoCodeEventLookupDto>> Handle(ListPromoCodeEventsQuery request, CancellationToken ct)
    {
        var scope = await PromoCodeScope.GetOrganizerScopeAsync(ctx, currentUser, ct);

        var events = ctx.Events.AsNoTracking().Where(e => e.Status != EventStatus.Cancelled);
        if (scope is { } organizerId)
            events = events.Where(e => e.OrganizerId == organizerId);

        return await events
            .OrderByDescending(e => e.StartsAtUtc)
            .Take(200)
            .Select(e => new PromoCodeEventLookupDto { Id = e.Id, Title = e.Title })
            .ToListAsync(ct);
    }
}