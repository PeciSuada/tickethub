namespace Market.Application.Modules.Catalog.Events.Queries.ListPublic;

public sealed class ListPublicEventsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListPublicEventsQuery, PageResult<PublicEventListItemDto>>
{
    public async Task<PageResult<PublicEventListItemDto>> Handle(ListPublicEventsQuery request, CancellationToken ct)
    {
        var nowUtc = DateTime.UtcNow;

        // Visibility rule: a draft or cancelled event, or one that has already ended, is never public.
        var q = ctx.Events
            .AsNoTracking()
            .Where(x => x.Status == EventStatus.Published && x.EndsAtUtc > nowUtc);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var text = request.Search.Trim();
            q = q.Where(x => x.Title.Contains(text) || x.Venue.Name.Contains(text));
        }

        if (request.EventCategoryId is not null)
            q = q.Where(x => x.EventCategoryId == request.EventCategoryId);

        if (request.CityId is not null)
            q = q.Where(x => x.Venue.CityId == request.CityId);

        if (request.From is not null)
        {
            var from = request.From.Value.UtcDateTime;
            q = q.Where(x => x.StartsAtUtc >= from);
        }

        if (request.To is not null)
        {
            var to = request.To.Value.UtcDateTime;
            q = q.Where(x => x.StartsAtUtc < to);
        }

        // The nearest event first. ThenBy(Id) keeps the order stable, so paging never skips or repeats rows.
        var projected = q
            .OrderBy(x => x.StartsAtUtc)
            .ThenBy(x => x.Id)
            .Select(x => new PublicEventListItemDto
            {
                Id = x.Id,
                Title = x.Title,
                StartsAtUtc = x.StartsAtUtc,
                EndsAtUtc = x.EndsAtUtc,
                EventCategoryId = x.EventCategoryId,
                EventCategoryName = x.EventCategory.Name,
                VenueId = x.VenueId,
                VenueName = x.Venue.Name,
                CityName = x.Venue.City.Name,
                OrganizerName = x.Organizer.DisplayName,
                ImageUrl = x.ImageUrl
            });

        var page = await PageResult<PublicEventListItemDto>.FromQueryableAsync(projected, request.Paging, ct);

        // One more query for the lowest prices of the events on this page (not one query per event).
        var ids = page.Items.Select(x => x.Id).ToList();
        var minPrices = await ctx.EventPrices
            .AsNoTracking()
            .Where(p => ids.Contains(p.EventId))
            .GroupBy(p => p.EventId)
            .Select(g => new { EventId = g.Key, MinPrice = g.Min(p => p.Price) })
            .ToDictionaryAsync(x => x.EventId, x => x.MinPrice, ct);

        foreach (var item in page.Items)
        {
            if (minPrices.TryGetValue(item.Id, out var minPrice))
                item.MinPrice = minPrice;
        }

        return page;
    }
}