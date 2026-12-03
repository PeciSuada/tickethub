using Market.Application.Modules.Catalog.Events;

namespace Market.Application.Modules.Catalog.EventPrices.Commands.Remove;

public sealed class RemoveEventPriceCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<RemoveEventPriceCommand, Unit>
{
    public async Task<Unit> Handle(RemoveEventPriceCommand request, CancellationToken ct)
    {
        int organizerId = await EventOwnership.GetOrganizerIdAsync(ctx, currentUser, ct);
        var ev = await EventOwnership.GetOwnedEventAsync(ctx, request.EventId, organizerId, ct);

        if (ev.Status == EventStatus.Cancelled)
            throw new MarketConflictException("Cijene otkazanog doga\u0111aja se ne mogu mijenjati.");

        var entity = await ctx.EventPrices
            .FirstOrDefaultAsync(x => x.EventId == ev.Id && x.SeatCategoryId == request.SeatCategoryId, ct);

        // Idempotent: a category without a price stays as it is.
        if (entity is null)
            return Unit.Value;

        // A published event must keep at least one price.
        if (ev.Status == EventStatus.Published)
        {
            bool otherPrices = await ctx.EventPrices
                .AnyAsync(x => x.EventId == ev.Id && x.SeatCategoryId != request.SeatCategoryId, ct);

            if (!otherPrices)
                throw new MarketConflictException("Objavljen doga\u0111aj mora imati barem jednu cijenu. Prvo ga vratite u nacrt.");
        }

        // Soft delete (BaseEntity).
        ctx.EventPrices.Remove(entity);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}