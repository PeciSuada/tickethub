namespace Market.Application.Modules.Catalog.Events.Queries.Lookups;

public sealed class GetEventLookupsQueryDto
{
    public required List<EventLookupItemDto> Categories { get; init; }
    public required List<EventVenueLookupItemDto> Venues { get; init; }
}

public sealed class EventLookupItemDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
}

public sealed class EventVenueLookupItemDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string CityName { get; init; }
}