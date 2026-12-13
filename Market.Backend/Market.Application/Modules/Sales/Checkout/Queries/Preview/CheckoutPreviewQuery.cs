namespace Market.Application.Modules.Sales.Checkout.Queries.Preview;

public sealed class CheckoutPreviewQuery : IRequest<CheckoutPreviewDto>
{
    public int ReservationId { get; set; }

    /// <summary>Currency code, empty = KM. (optional)</summary>
    public string? Currency { get; set; }

    /// <summary>Promo code. (optional)</summary>
    public string? PromoCode { get; set; }
}