namespace Market.Application.Modules.Catalog.Events.Queries.List;

/// <summary>
/// Filters and projection shared by the organizer list and the admin list.
/// </summary>
internal static class EventListHelper
{
    public static IQueryable<EventEntity> ApplyFilters(
        IQueryable<EventEntity> q, string? search, EventStatus? status, int? eventCategoryId)
    {
        if (!string.IsNullOrWhiteSpace(search))
        {
            var text = search.Trim();
            q = q.Where(x => x.Title.Contains(text) || x.Venue.Name.Contains(text));
        }

        if (status is not null)
            q = q.Where(x => x.Status == status.Value);

        if (eventCategoryId is not null)
            q = q.Where(x => x.EventCategoryId == eventCategoryId);

        return q;
    }

    public static IQueryable<EventListItemDto> Project(IQueryable<EventEntity> q)
    {
        // ThenBy(Id) keeps the order stable (start times can be equal), so paging never skips or repeats rows.
        return q
            .OrderByDescending(x => x.StartsAtUtc)
            .ThenBy(x => x.Id)
            .Select(x => new EventListItemDto
            {
                Id = x.Id,
                Title = x.Title,
                StartsAtUtc = x.StartsAtUtc,
                EndsAtUtc = x.EndsAtUtc,
                Status = (int)x.Status,
                EventCategoryId = x.EventCategoryId,
                EventCategoryName = x.EventCategory.Name,
                VenueId = x.VenueId,
                VenueName = x.Venue.Name,
                CityName = x.Venue.City.Name,
                OrganizerName = x.Organizer.DisplayName,
                ImageUrl = x.ImageUrl
            });
    }
}