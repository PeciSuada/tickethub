namespace Market.Application.Modules.Catalog.Events.Commands.Create;

/// <summary>
/// Creates an event of the logged-in organizer. There is no organizer id: it comes from the access token.
/// </summary>
public sealed class CreateEventCommand : IRequest<int>
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public DateTime StartsAtUtc { get; set; }
    public DateTime EndsAtUtc { get; set; }
    public int EventCategoryId { get; set; }
    public int VenueId { get; set; }

    /// <summary>
    /// Draft (default) or Published. A new event cannot be created as cancelled.
    /// </summary>
    public EventStatus Status { get; set; } = EventStatus.Draft;
}