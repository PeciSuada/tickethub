namespace Market.Application.Modules.Sales.PromoCodes.Queries.Check;

public sealed class CheckPromoCodeQueryHandler(IAppDbContext ctx)
    : IRequestHandler<CheckPromoCodeQuery, CheckPromoCodeDto>
{
    public async Task<CheckPromoCodeDto> Handle(CheckPromoCodeQuery request, CancellationToken ct)
    {
        var promo = await PromoCodeRules.GetUsableAsync(ctx, request.Code, request.EventId, DateTime.UtcNow, ct);

        return new CheckPromoCodeDto { Code = promo.Code, DiscountPercent = promo.DiscountPercent };
    }
}