namespace Market.Application.Modules.Catalog.Events.Commands.Create;

public sealed class CreateEventCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<CreateEventCommand, int>
{
    public async Task<int> Handle(CreateEventCommand request, CancellationToken ct)
    {
        // Input format (required fields, lengths, dates) is checked by CreateEventCommandValidator.
        int organizerId = await EventOwnership.GetOrganizerIdAsync(ctx, currentUser, ct);

        await EventRules.EnsureCategoryUsableAsync(ctx, request.EventCategoryId, ct);
        await EventRules.EnsureVenueUsableAsync(ctx, request.VenueId, ct);
        await EventRules.EnsureVenueFreeAsync(ctx, request.VenueId, request.StartsAtUtc, request.EndsAtUtc, 0, ct);

        // The prices are entered after the event exists, so a new event cannot be published yet.
        if (request.Status == EventStatus.Published)
            throw new MarketConflictException("Doga\u0111aj se mo\u017ee objaviti tek kad mu se unesu cijene. Sa\u010duvajte ga kao nacrt, unesite cijene pa ga objavite.");

        var entity = new EventEntity
        {
            OrganizerId = organizerId,
            EventCategoryId = request.EventCategoryId,
            VenueId = request.VenueId,
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            StartsAtUtc = request.StartsAtUtc,
            EndsAtUtc = request.EndsAtUtc,
            Status = request.Status
        };

        ctx.Events.Add(entity);
        await ctx.SaveChangesAsync(ct);

        return entity.Id;
    }
}