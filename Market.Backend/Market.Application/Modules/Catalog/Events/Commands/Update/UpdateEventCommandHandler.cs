namespace Market.Application.Modules.Catalog.Events.Commands.Update;

public sealed class UpdateEventCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<UpdateEventCommand, Unit>
{
    public async Task<Unit> Handle(UpdateEventCommand request, CancellationToken ct)
    {
        int organizerId = await EventOwnership.GetOrganizerIdAsync(ctx, currentUser, ct);

        // Found by id AND organizer: another organizer's event is "not found".
        var entity = await EventOwnership.GetOwnedEventAsync(ctx, request.Id, organizerId, ct);

        if (entity.Status == EventStatus.Cancelled)
            throw new MarketConflictException("Otkazan doga\u0111aj se ne mo\u017ee mijenjati.");

        // A category or venue that was disabled later stays on the event until the organizer changes it.
        if (entity.EventCategoryId != request.EventCategoryId)
            await EventRules.EnsureCategoryUsableAsync(ctx, request.EventCategoryId, ct);

        if (entity.VenueId != request.VenueId)
            await EventRules.EnsureVenueUsableAsync(ctx, request.VenueId, ct);

        if (request.Status != EventStatus.Cancelled)
            await EventRules.EnsureVenueFreeAsync(ctx, request.VenueId, request.StartsAtUtc, request.EndsAtUtc, entity.Id, ct);

        // Publishing needs at least one price (the price list is set on the prices page of the event).
        if (request.Status == EventStatus.Published && entity.Status != EventStatus.Published)
        {
            bool hasPrices = await ctx.EventPrices.AnyAsync(p => p.EventId == entity.Id, ct);

            if (!hasPrices)
                throw new MarketConflictException("Doga\u0111aj se ne mo\u017ee objaviti dok nema nijednu cijenu. Prvo unesite cijene.");
        }

        entity.Title = request.Title.Trim();
        entity.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        entity.StartsAtUtc = request.StartsAtUtc;
        entity.EndsAtUtc = request.EndsAtUtc;
        entity.EventCategoryId = request.EventCategoryId;
        entity.VenueId = request.VenueId;
        entity.Status = request.Status;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}