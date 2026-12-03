namespace Market.Application.Modules.Catalog.Events.Queries.GetMyById;

public sealed class GetMyEventByIdQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetMyEventByIdQuery, GetMyEventByIdQueryDto>
{
    public async Task<GetMyEventByIdQueryDto> Handle(GetMyEventByIdQuery request, CancellationToken ct)
    {
        int organizerId = await EventOwnership.GetOrganizerIdAsync(ctx, currentUser, ct);

        // Id AND organizer in the same condition: another organizer's event is "not found" (404), not "forbidden".
        var dto = await ctx.Events
            .AsNoTracking()
            .Where(x => x.Id == request.Id && x.OrganizerId == organizerId)
            .Select(x => new GetMyEventByIdQueryDto
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                StartsAtUtc = x.StartsAtUtc,
                EndsAtUtc = x.EndsAtUtc,
                EventCategoryId = x.EventCategoryId,
                VenueId = x.VenueId,
                Status = (int)x.Status,
                ImageUrl = x.ImageUrl
            })
            .FirstOrDefaultAsync(ct);

        if (dto is null)
            throw new MarketNotFoundException($"Doga\u0111aj (ID={request.Id}) nije prona\u0111en.");

        return dto;
    }
}