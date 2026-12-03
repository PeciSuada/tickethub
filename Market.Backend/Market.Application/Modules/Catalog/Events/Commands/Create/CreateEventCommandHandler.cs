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