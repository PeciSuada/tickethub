namespace Market.Application.Modules.Catalog.Events.Queries.GetPublicDetails;

public sealed class GetPublicEventDetailsQueryDto
{
    public required int Id { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }
    public required DateTime StartsAtUtc { get; init; }
    public required DateTime EndsAtUtc { get; init; }
    public required string EventCategoryName { get; init; }
    public required string VenueName { get; init; }
    public required string VenueAddress { get; init; }
    public required string CityName { get; init; }
    public required string OrganizerName { get; init; }
    public string? ImageUrl { get; init; }

    /// <summary>
    /// How many seats the buyer can choose at once.
    /// </summary>
    public required int MaxSeatsPerSelection { get; init; }

    /// <summary>
    /// Legend of the seat map: the seat categories that have a price for this event.
    /// </summary>
    public required List<PublicEventSeatCategoryDto> Categories { get; init; }

    public required List<PublicEventSectorDto> Sectors { get; init; }
}

public sealed class PublicEventSeatCategoryDto
{
    public required int SeatCategoryId { get; init; }
    public required string Name { get; init; }
    public required string ColorHex { get; init; }

    /// <summary>
    /// Price of one seat of this category in KM.
    /// </summary>
    public required decimal Price { get; init; }
}

public sealed class PublicEventSectorDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required List<PublicEventSeatDto> Seats { get; init; }
}

public sealed class PublicEventSeatDto
{
    public required int Id { get; init; }
    public required string RowLabel { get; init; }
    public required int Number { get; init; }
    public required int SeatCategoryId { get; init; }

    /// <summary>
    /// Price in KM from the price list of the event. Null = this seat category has no price, so the seat cannot be sold.
    /// </summary>
    public decimal? Price { get; init; }

    /// <summary>
    /// True when the seat cannot be bought any more.
    /// </summary>
    public required bool IsTaken { get; init; }
}