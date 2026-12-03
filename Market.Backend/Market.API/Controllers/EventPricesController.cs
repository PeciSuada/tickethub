using Market.Application.Modules.Catalog.EventPrices.Commands.Remove;
using Market.Application.Modules.Catalog.EventPrices.Commands.Set;
using Market.Application.Modules.Catalog.EventPrices.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

/// <summary>
/// Price list of an event. Only the organizer who owns the event can read or change it
/// (the handlers look the event up together with the organizer from the token).
/// </summary>
[ApiController]
[Route("Events/{eventId:int}/prices")]
public class EventPricesController(ISender sender) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PolicyNames.Organizer)]
    public async Task<List<EventPriceItemDto>> List(int eventId, CancellationToken ct)
    {
        var result = await sender.Send(new ListEventPricesQuery { EventId = eventId }, ct);
        return result;
    }

    [HttpPut("{seatCategoryId:int}")]
    [Authorize(Policy = PolicyNames.Organizer)]
    public async Task Set(int eventId, int seatCategoryId, SetEventPriceCommand command, CancellationToken ct)
    {
        // IDs from the route take precedence
        command.EventId = eventId;
        command.SeatCategoryId = seatCategoryId;
        await sender.Send(command, ct);
        // no return -> 204 No Content
    }

    [HttpDelete("{seatCategoryId:int}")]
    [Authorize(Policy = PolicyNames.Organizer)]
    public async Task Remove(int eventId, int seatCategoryId, CancellationToken ct)
    {
        await sender.Send(new RemoveEventPriceCommand { EventId = eventId, SeatCategoryId = seatCategoryId }, ct);
        // no return -> 204 No Content
    }
}