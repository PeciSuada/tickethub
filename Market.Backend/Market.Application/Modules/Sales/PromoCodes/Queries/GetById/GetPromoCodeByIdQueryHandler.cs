namespace Market.Application.Modules.Sales.PromoCodes.Queries.GetById;

public sealed class GetPromoCodeByIdQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetPromoCodeByIdQuery, PromoCodeDto>
{
    public async Task<PromoCodeDto> Handle(GetPromoCodeByIdQuery request, CancellationToken ct)
    {
        var scope = await PromoCodeScope.GetOrganizerScopeAsync(ctx, currentUser, ct);

        var dto = await PromoCodeScope.Visible(ctx.PromoCodes.AsNoTracking(), scope)
            .Where(x => x.Id == request.Id)
            .Select(x => new PromoCodeDto
            {
                Id = x.Id,
                Code = x.Code,
                DiscountPercent = x.DiscountPercent,
                ValidFromUtc = x.ValidFromUtc,
                ValidToUtc = x.ValidToUtc,
                MaxUses = x.MaxUses,
                UsedCount = x.UsedCount,
                IsActive = x.IsActive,
                EventId = x.EventId,
                EventTitle = x.Event != null ? x.Event.Title : null
            })
            .FirstOrDefaultAsync(ct);

        if (dto is null)
            throw new MarketNotFoundException($"Promo kod (ID={request.Id}) nije prona\u0111en.");

        return dto;
    }
}