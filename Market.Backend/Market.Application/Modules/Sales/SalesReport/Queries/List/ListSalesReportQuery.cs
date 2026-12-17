namespace Market.Application.Modules.Sales.SalesReport.Queries.List;

public sealed class ListSalesReportQuery : BasePagedQuery<SalesReportRowDto>
{
    /// <summary>Payments from this day (the date part counts). (optional)</summary>
    public DateTime? From { get; init; }

    /// <summary>Payments until this day, the day is included. (optional)</summary>
    public DateTime? To { get; init; }

    /// <summary>Search by event title (contains). (optional)</summary>
    public string? Search { get; init; }
}