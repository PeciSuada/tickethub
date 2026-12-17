using Market.Application.Modules.Sales.SalesReport;
using Market.Application.Modules.Sales.SalesReport.Queries.Export;
using Market.Application.Modules.Sales.SalesReport.Queries.List;
using Market.Application.Modules.Sales.SalesReport.Queries.Totals;
using Market.Shared.Constants;

namespace Market.API.Controllers;

/// <summary>
/// Sales report per event. The admin sees all events, the organizer only his own (the organizer comes from the token).
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.AdminOrOrganizer)]
public class SalesReportController(ISender sender) : ControllerBase
{
    // Rows per event for the period, with search and paging.
    [HttpGet]
    public async Task<PageResult<SalesReportRowDto>> List([FromQuery] ListSalesReportQuery query, CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        return result;
    }

    // Sums over the whole filter (not only over the current page).
    [HttpGet("totals")]
    public async Task<SalesReportTotalsDto> Totals([FromQuery] GetSalesReportTotalsQuery query, CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        return result;
    }

    // The same report as a CSV file (all rows of the filter).
    [HttpGet("export")]
    public async Task<IActionResult> Export([FromQuery] ExportSalesReportQuery query, CancellationToken ct)
    {
        var file = await sender.Send(query, ct);
        return File(file.Content, "text/csv", file.FileName);
    }
}