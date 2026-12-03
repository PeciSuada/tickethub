namespace Market.Application.Modules.Catalog.Events.Queries.List;

public sealed class EventListItemDto
{
    public required int Id { get; init; }
    public required string Title { get; init; }
    public required DateTime StartsAtUtc { get; init; }
    public required DateTime EndsAtUtc { get; init; }

    /// <summary>
    /// 0 = Draft, 1 = Published, 2 = Cancelled (the number, so it does not depend on the JSON enum settings).
    /// </summary>
    public required int Status { get; init; }

    public required int EventCategoryId { get; init; }
    public required string EventCategoryName { get; init; }
    public required int VenueId { get; init; }
    public required string VenueName { get; init; }
    public required string CityName { get; init; }
    public required string OrganizerName { get; init; }
    public string? ImageUrl { get; init; }
}