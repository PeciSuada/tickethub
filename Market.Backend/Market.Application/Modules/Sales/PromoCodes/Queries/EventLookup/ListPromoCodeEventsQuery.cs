namespace Market.Application.Modules.Sales.PromoCodes.Queries.EventLookup;

/// <summary>
/// Events a code can be tied to (dropdown of the form): all events for the admin, the own events for an organizer.
/// </summary>
public sealed class ListPromoCodeEventsQuery : IRequest<List<PromoCodeEventLookupDto>>
{
}

public sealed class PromoCodeEventLookupDto
{
    public required int Id { get; init; }
    public required string Title { get; init; }
}