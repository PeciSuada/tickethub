namespace Market.Application.Modules.Sales.Reservations.Queries.GetQuote;

/// <summary>
/// Price of the own active reservation in another currency (e.g. EUR), calculated with the exchange rate valid now.
/// </summary>
public sealed class GetReservationQuoteQuery : IRequest<ReservationQuoteDto>
{
    public int Id { get; set; }

    /// <summary>Target currency code (case-insensitive), e.g. "EUR".</summary>
    public string Currency { get; set; } = string.Empty;
}