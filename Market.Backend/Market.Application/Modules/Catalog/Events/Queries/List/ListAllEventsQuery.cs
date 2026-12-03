namespace Market.Application.Modules.Catalog.Events.Queries.List;

/// <summary>
/// All events of all organizers (admin overview, read only).
/// </summary>
public sealed class ListAllEventsQuery : BasePagedQuery<EventListItemDto>
{
    /// <summary>
    /// Searches the title and the venue name.
    /// </summary>
    public string? Search { get; init; }
    public EventStatus? Status { get; init; }
    public int? EventCategoryId { get; init; }
}