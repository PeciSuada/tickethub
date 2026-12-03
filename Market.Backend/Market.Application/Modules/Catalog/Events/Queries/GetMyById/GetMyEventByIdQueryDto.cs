namespace Market.Application.Modules.Catalog.Events.Queries.GetMyById;

public sealed class GetMyEventByIdQueryDto
{
    public required int Id { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }
    public required DateTime StartsAtUtc { get; init; }
    public required DateTime EndsAtUtc { get; init; }
    public required int EventCategoryId { get; init; }
    public required int VenueId { get; init; }

    /// <summary>
    /// 0 = Draft, 1 = Published, 2 = Cancelled.
    /// </summary>
    public required int Status { get; init; }

    public string? ImageUrl { get; init; }
}