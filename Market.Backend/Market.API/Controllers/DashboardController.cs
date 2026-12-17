using Market.Application.Modules.Sales.Dashboard;
using Market.Application.Modules.Sales.Dashboard.Queries.Get;
using Market.Shared.Constants;

namespace Market.API.Controllers;

/// <summary>
/// Statistics for the admin (all events) and the organizer (only his own events: the organizer comes from the token).
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.AdminOrOrganizer)]
public class DashboardController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<DashboardDto> Get(CancellationToken ct)
    {
        var result = await sender.Send(new GetDashboardQuery(), ct);
        return result;
    }
}