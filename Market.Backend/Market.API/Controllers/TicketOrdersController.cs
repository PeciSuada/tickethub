using Market.Application.Modules.Sales.Checkout;
using Market.Application.Modules.Sales.Checkout.Commands.Pay;
using Market.Application.Modules.Sales.Checkout.Queries.Preview;

namespace Market.API.Controllers;

/// <summary>
/// Payment of a reservation (ticket orders). Works only with the own reservations (the buyer comes from the token).
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize]
public class TicketOrdersController(ISender sender) : ControllerBase
{
    // Price breakdown: seats, promo discount, total in KM and the amount in the chosen currency.
    [HttpGet("preview")]
    public async Task<CheckoutPreviewDto> Preview([FromQuery] CheckoutPreviewQuery query, CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        return result;
    }

    // Pays the reservation: order + seats + payment + promo use + reservation completed, in one transaction.
    [HttpPost("pay")]
    public async Task<PaymentResultDto> Pay(PayReservationCommand command, CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return result;
    }
}