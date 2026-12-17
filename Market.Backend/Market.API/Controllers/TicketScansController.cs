using Market.Application.Modules.Sales.TicketScans;
using Market.Application.Modules.Sales.TicketScans.Commands.Validate;
using Market.Application.Modules.Sales.TicketScans.Queries.ListEvents;
using Market.Shared.Constants;

namespace Market.API.Controllers;

/// <summary>
/// Entrance control. Only users with the Scanner role (claim is_scanner) can call it: 401 without a token, 403 for others.
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.Scanner)]
public class TicketScansController(ISender sender) : ControllerBase
{
    // The events the scanner can choose from (published, not ended yet).
    [HttpGet("events")]
    public async Task<List<ScanEventDto>> ListEvents(CancellationToken ct)
    {
        var result = await sender.Send(new ListScanEventsQuery(), ct);
        return result;
    }

    // Checks the code from the QR code for the given event and, if it is valid, marks the ticket as used (exactly once).
    // The answer is always 200 with an Outcome (Accepted, Unknown, AlreadyUsed, Cancelled, WrongEvent): a rejected ticket
    // is a normal result of the control, not an error.
    [HttpPost("validate")]
    public async Task<ValidateTicketResultDto> Validate([FromBody] ValidateTicketCommand command, CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return result;
    }
}