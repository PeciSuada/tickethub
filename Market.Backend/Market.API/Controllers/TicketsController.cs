using Market.Application.Modules.Sales.Tickets;
using Market.Application.Modules.Sales.Tickets.Queries.ListByOrder;
using Market.Application.Modules.Sales.Tickets.Queries.ListMine;

namespace Market.API.Controllers;

/// <summary>
/// Tickets of the logged-in buyer (the buyer comes from the token).
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize]
public class TicketsController(ISender sender) : ControllerBase
{
    // All tickets of the logged-in buyer (search by event, filter by status, paging).
    [HttpGet("mine")]
    public async Task<PageResult<TicketDto>> ListMine([FromQuery] ListMyTicketsQuery query, CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        return result;
    }

    // Tickets of one own order (404 for somebody else's order).
    [HttpGet("order/{orderId:int}")]
    public async Task<List<TicketDto>> ListByOrder(int orderId, CancellationToken ct)
    {
        var result = await sender.Send(new ListOrderTicketsQuery { OrderId = orderId }, ct);
        return result;
    }
}