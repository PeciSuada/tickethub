namespace Market.Application.Modules.Catalog.Events.Queries.List;

/// <summary>
/// Events of the logged-in organizer. There is no organizer filter on purpose:
/// a filter that comes from the client could be changed to see somebody else's events.
/// </summary>
public sealed class ListMyEventsQuery : BasePagedQuery<EventListItemDto>
{
    /// <summary>
    /// Searches the title and the venue name.
    /// </summary>
    public string? Search { get; init; }
    public EventStatus? Status { get; init; }
    public int? EventCategoryId { get; init; }
}