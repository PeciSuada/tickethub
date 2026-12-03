namespace Market.Application.Modules.Catalog.EventPrices.Queries.List;

/// <summary>
/// Price list of an own event: one row for every seat category that has seats in the venue of the event.
/// </summary>
public sealed class ListEventPricesQuery : IRequest<List<EventPriceItemDto>>
{
    public required int EventId { get; set; }
}