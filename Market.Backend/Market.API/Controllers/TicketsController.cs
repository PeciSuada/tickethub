using Market.Application.Modules.Sales.Tickets;
using Market.Application.Modules.Sales.Tickets.Queries.ListByOrder;

namespace Market.API.Controllers;

/// <summary>
/// Tickets of the logged-in buyer (the buyer comes from the token).
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize]
public class TicketsController(ISender sender) : ControllerBase
{
    // Tickets of one own order (404 for somebody else's order).
    [HttpGet("order/{orderId:int}")]
    public async Task<List<TicketDto>> ListByOrder(int orderId, CancellationToken ct)
    {
        var result = await sender.Send(new ListOrderTicketsQuery { OrderId = orderId }, ct);
        return result;
    }
}