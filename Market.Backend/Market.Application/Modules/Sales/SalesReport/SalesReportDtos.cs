namespace Market.Application.Modules.Sales.SalesReport;

/// <summary>One row of the report: the payments of one event in the chosen period. Money is in KM (saved amounts).</summary>
public sealed class SalesReportRowDto
{
    public required int EventId { get; init; }
    public required string Title { get; init; }
    public required DateTime StartsAtUtc { get; init; }
    public required string OrganizerName { get; init; }

    /// <summary>Number of paid orders.</summary>
    public required int Orders { get; init; }

    /// <summary>Tickets of those orders.</summary>
    public required int TicketsSold { get; init; }

    /// <summary>Tickets of the orders that were refunded.</summary>
    public required int TicketsRefunded { get; init; }

    /// <summary>All payments (also the refunded ones).</summary>
    public required decimal GrossBase { get; init; }

    public required decimal RefundedBase { get; init; }

    /// <summary>What stayed: only the payments that were not refunded.</summary>
    public required decimal NetBase { get; init; }
}

/// <summary>Sums over the whole filter (not only over the current page).</summary>
public sealed class SalesReportTotalsDto
{
    public required int Events { get; init; }
    public required int Orders { get; init; }
    public required int TicketsSold { get; init; }
    public required int TicketsRefunded { get; init; }
    public required decimal GrossBase { get; init; }
    public required decimal RefundedBase { get; init; }
    public required decimal NetBase { get; init; }
}

public sealed class SalesReportFileDto
{
    public required string FileName { get; init; }
    public required byte[] Content { get; init; }
}