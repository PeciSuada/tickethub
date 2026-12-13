using Market.Application.Modules.Sales.Reservations;
using Market.Application.Modules.Sales.Reservations.Commands.Cancel;
using Market.Application.Modules.Sales.Reservations.Commands.Create;
using Market.Application.Modules.Sales.Reservations.Queries.GetActive;
using Market.Application.Modules.Sales.Reservations.Queries.GetMine;
using Market.Application.Modules.Sales.Reservations.Queries.GetQuote;

namespace Market.API.Controllers;

/// <summary>
/// Seat reservations of the logged-in buyer. Every action works only with the own reservations (the buyer comes from the token).
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize]
public class ReservationsController(ISender sender) : ControllerBase
{
    // Holds the chosen seats. 409 when a seat is already taken or a rule is broken.
    [HttpPost]
    public async Task<ReservationDetailsDto> Create(CreateReservationCommand command, CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return result;
    }

    // The own active reservation of an event, 204 No Content when there is none.
    [HttpGet("active")]
    public async Task<ActionResult<ReservationDetailsDto>> GetActive([FromQuery] GetActiveReservationQuery query, CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        if (result is null)
            return NoContent();

        return result;
    }

    // All own active reservations (every event). An empty list may come as 204 No Content.
    [HttpGet("mine")]
    public async Task<List<ReservationDetailsDto>> GetMine(CancellationToken ct)
    {
        return await sender.Send(new GetMyReservationsQuery(), ct);
    }

    // The total of the own active reservation in another currency, e.g. /Reservations/5/quote?currency=EUR.
    [HttpGet("{id:int}/quote")]
    public async Task<ReservationQuoteDto> GetQuote(int id, [FromQuery] string currency, CancellationToken ct)
    {
        return await sender.Send(new GetReservationQuoteQuery { Id = id, Currency = currency }, ct);
    }

    [HttpDelete("{id:int}")]
    public async Task Cancel(int id, CancellationToken ct)
    {
        await sender.Send(new CancelReservationCommand { Id = id }, ct);
        // no return -> 204 No Content
    }
}