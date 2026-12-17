namespace Market.Application.Modules.Sales.SalesReport;

/// <summary>The filter of the report without paging (totals and CSV export).</summary>
public abstract class SalesReportFilter
{
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public string? Search { get; init; }
}