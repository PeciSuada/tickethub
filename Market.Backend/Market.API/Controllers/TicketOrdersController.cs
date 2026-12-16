using Market.Application.Modules.Sales.Checkout;
using Market.Application.Modules.Sales.Checkout.Commands.Cancel;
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

    // Cancels an own paid order and gives the money back with the saved currency, amount and rate.
    // 409 when the refund deadline has passed, a ticket was already used or the order is not paid.
    [HttpPost("{orderId:int}/cancel")]
    public async Task<RefundResultDto> Cancel(int orderId, CancellationToken ct)
    {
        var result = await sender.Send(new CancelOrderCommand { OrderId = orderId }, ct);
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