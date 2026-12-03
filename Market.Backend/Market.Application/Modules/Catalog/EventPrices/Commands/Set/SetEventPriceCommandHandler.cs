using Market.Application.Modules.Catalog.Events;

namespace Market.Application.Modules.Catalog.EventPrices.Commands.Set;

public sealed class SetEventPriceCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<SetEventPriceCommand, Unit>
{
    public async Task<Unit> Handle(SetEventPriceCommand request, CancellationToken ct)
    {
        int organizerId = await EventOwnership.GetOrganizerIdAsync(ctx, currentUser, ct);
        var ev = await EventOwnership.GetOwnedEventAsync(ctx, request.EventId, organizerId, ct);

        if (ev.Status == EventStatus.Cancelled)
            throw new MarketConflictException("Cijene otkazanog doga\u0111aja se ne mogu mijenjati.");

        var category = await ctx.SeatCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.SeatCategoryId, ct);

        if (category is null)
            throw new MarketNotFoundException($"Kategorija sjedi\u0161ta (ID={request.SeatCategoryId}) nije prona\u0111ena.");

        // A price makes sense only for a category that has seats in the venue of the event.
        bool usedInVenue = await ctx.Seats
            .AnyAsync(s => s.Sector.VenueId == ev.VenueId && s.SeatCategoryId == request.SeatCategoryId, ct);

        if (!usedInVenue)
            throw new MarketConflictException($"Kategorija sjedi\u0161ta {category.Name} nema sjedi\u0161ta u dvorani ovog doga\u0111aja.");

        var price = decimal.Round(request.Price, 2);

        var entity = await ctx.EventPrices
            .FirstOrDefaultAsync(x => x.EventId == ev.Id && x.SeatCategoryId == request.SeatCategoryId, ct);

        if (entity is null)
        {
            ctx.EventPrices.Add(new EventPriceEntity
            {
                EventId = ev.Id,
                SeatCategoryId = request.SeatCategoryId,
                Price = price
            });
        }
        else
        {
            entity.Price = price;
        }

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}