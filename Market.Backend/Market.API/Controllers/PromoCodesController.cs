using Market.Application.Modules.Sales.PromoCodes;
using Market.Application.Modules.Sales.PromoCodes.Commands.Create;
using Market.Application.Modules.Sales.PromoCodes.Commands.Delete;
using Market.Application.Modules.Sales.PromoCodes.Commands.Update;
using Market.Application.Modules.Sales.PromoCodes.Queries.Check;
using Market.Application.Modules.Sales.PromoCodes.Queries.EventLookup;
using Market.Application.Modules.Sales.PromoCodes.Queries.GetById;
using Market.Application.Modules.Sales.PromoCodes.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

/// <summary>
/// Promo codes. The admin manages all codes, an organizer only his own (the user comes from the token).
/// A logged-in buyer can only check a code (GET /PromoCodes/check).
/// </summary>
[ApiController]
[Route("[controller]")]
public class PromoCodesController(ISender sender) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PolicyNames.AdminOrOrganizer)]
    public async Task<PageResult<PromoCodeDto>> List([FromQuery] ListPromoCodesQuery query, CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        return result;
    }

    // Events the code can be tied to (dropdown of the form).
    [HttpGet("events")]
    [Authorize(Policy = PolicyNames.AdminOrOrganizer)]
    public async Task<List<PromoCodeEventLookupDto>> Events(CancellationToken ct)
    {
        var result = await sender.Send(new ListPromoCodeEventsQuery(), ct);
        return result;
    }

    // Any logged-in buyer: is the code usable for this event now? 404 = no such code, 409 = the reason why not.
    [HttpGet("check")]
    public async Task<CheckPromoCodeDto> Check([FromQuery] CheckPromoCodeQuery query, CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        return result;
    }

    [HttpGet("{id:int}")]
    [Authorize(Policy = PolicyNames.AdminOrOrganizer)]
    public async Task<PromoCodeDto> GetById(int id, CancellationToken ct)
    {
        var result = await sender.Send(new GetPromoCodeByIdQuery { Id = id }, ct);
        return result;
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.AdminOrOrganizer)]
    public async Task<ActionResult<int>> Create(CreatePromoCodeCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = PolicyNames.AdminOrOrganizer)]
    public async Task Update(int id, UpdatePromoCodeCommand command, CancellationToken ct)
    {
        // ID from the route takes precedence
        command.Id = id;
        await sender.Send(command, ct);
        // no return -> 204 No Content
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = PolicyNames.AdminOrOrganizer)]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeletePromoCodeCommand { Id = id }, ct);
        // no return -> 204 No Content
    }
}