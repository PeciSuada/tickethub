namespace Market.Application.Modules.Sales.Reservations.Queries.GetQuote;

public sealed class ReservationQuoteDto
{
    public required int ReservationId { get; init; }

    /// <summary>Code of the base currency (KM), from the settings.</summary>
    public required string BaseCurrency { get; init; }

    /// <summary>Total of the reservation in the base currency.</summary>
    public required decimal TotalBase { get; init; }

    /// <summary>Currency of the quote, e.g. "EUR".</summary>
    public required string Currency { get; init; }

    /// <summary>Total in <see cref="Currency"/>, rounded to the decimal places of that currency.</summary>
    public required decimal TotalConverted { get; init; }

    /// <summary>How many KM one unit of <see cref="Currency"/> is worth (e.g. 1.95583 for EUR).</summary>
    public required decimal CurrencyRateToBase { get; init; }

    /// <summary>Since when the applied rate is valid (UTC).</summary>
    public required DateTime RateDateUtc { get; init; }
}