namespace Market.Application.Modules.Catalog.Events.Queries.ListPublic;

/// <summary>
/// Public list of events (no login needed): only published events that have not ended yet.
/// Nothing here comes from the logged-in user, so every visitor sees the same events.
/// </summary>
public sealed class ListPublicEventsQuery : BasePagedQuery<PublicEventListItemDto>
{
    /// <summary>
    /// Searches the title and the venue name.
    /// </summary>
    public string? Search { get; init; }

    public int? EventCategoryId { get; init; }

    /// <summary>
    /// City of the venue.
    /// </summary>
    public int? CityId { get; init; }

    /// <summary>
    /// Events that start at this moment or later (the client sends the start of the chosen day).
    /// </summary>
    public DateTimeOffset? From { get; init; }

    /// <summary>
    /// Events that start before this moment (exclusive upper limit).
    /// </summary>
    public DateTimeOffset? To { get; init; }
}