using Market.Application.Modules.Catalog.Events.Queries.Lookups;

namespace Market.Application.Modules.Catalog.Events.Queries.PublicFilters;

public sealed class GetPublicEventFiltersQueryDto
{
    public required List<EventLookupItemDto> Categories { get; init; }
    public required List<EventLookupItemDto> Cities { get; init; }
}