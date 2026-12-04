namespace Market.Application.Modules.Catalog.Events.Queries.ListPublic;

public sealed class PublicEventListItemDto
{
    public required int Id { get; init; }
    public required string Title { get; init; }
    public required DateTime StartsAtUtc { get; init; }
    public required DateTime EndsAtUtc { get; init; }
    public required int EventCategoryId { get; init; }
    public required string EventCategoryName { get; init; }
    public required int VenueId { get; init; }
    public required string VenueName { get; init; }
    public required string CityName { get; init; }
    public required string OrganizerName { get; init; }
    public string? ImageUrl { get; init; }

    /// <summary>
    /// The lowest ticket price of the event in KM ("from 20 KM"). Null when the event has no price.
    /// </summary>
    public decimal? MinPrice { get; set; }
}