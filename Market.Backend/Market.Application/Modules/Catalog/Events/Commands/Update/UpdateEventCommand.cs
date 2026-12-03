namespace Market.Application.Modules.Catalog.Events.Commands.Update;

public sealed class UpdateEventCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public DateTime StartsAtUtc { get; set; }
    public DateTime EndsAtUtc { get; set; }
    public int EventCategoryId { get; set; }
    public int VenueId { get; set; }
    public EventStatus Status { get; set; }
}