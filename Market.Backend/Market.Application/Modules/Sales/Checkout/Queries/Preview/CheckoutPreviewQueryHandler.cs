namespace Market.Application.Modules.Sales.Checkout.Queries.Preview;

public sealed class CheckoutPreviewQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser, ICurrencyConverter converter)
    : IRequestHandler<CheckoutPreviewQuery, CheckoutPreviewDto>
{
    public async Task<CheckoutPreviewDto> Handle(CheckoutPreviewQuery request, CancellationToken ct)
    {
        int userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        var nowUtc = DateTime.UtcNow;

        var reservation = await CheckoutCalculator.LoadPayableAsync(ctx, request.ReservationId, userId, nowUtc, ct);
        var pricing = await CheckoutCalculator.CalculateAsync(
            ctx, converter, reservation, request.PromoCode, request.Currency, nowUtc, ct);

        return new CheckoutPreviewDto
        {
            ReservationId = reservation.Id,
            BaseCurrency = pricing.BaseCurrency,
            SubtotalBase = pricing.SubtotalBase,
            PromoCode = pricing.Promo?.Code,
            DiscountPercent = pricing.DiscountPercent,
            DiscountBase = pricing.DiscountBase,
            TotalBase = pricing.TotalBase,
            Currency = pricing.Currency,
            Amount = pricing.Amount,
            RateToBase = pricing.RateToBase,
            RateDateUtc = pricing.RateDateUtc
        };
    }
}