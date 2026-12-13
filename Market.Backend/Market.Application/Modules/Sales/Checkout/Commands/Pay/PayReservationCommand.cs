namespace Market.Application.Modules.Sales.Checkout.Commands.Pay;

public sealed class PayReservationCommand : IRequest<PaymentResultDto>
{
    public int ReservationId { get; set; }

    /// <summary>Currency code, empty = KM. (optional)</summary>
    public string? Currency { get; set; }

    /// <summary>Promo code. (optional)</summary>
    public string? PromoCode { get; set; }

    /// <summary>Card number (the fake provider declines numbers that end with 0002). It is never stored.</summary>
    public string CardNumber { get; set; } = string.Empty;

    public string CardHolder { get; set; } = string.Empty;
}