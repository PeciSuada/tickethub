namespace Market.Application.Modules.Sales.PromoCodes.Queries.List;

public sealed class ListPromoCodesQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListPromoCodesQuery, PageResult<PromoCodeDto>>
{
    public async Task<PageResult<PromoCodeDto>> Handle(ListPromoCodesQuery request, CancellationToken ct)
    {
        var scope = await PromoCodeScope.GetOrganizerScopeAsync(ctx, currentUser, ct);

        // The owner filter comes first and is always applied.
        var q = PromoCodeScope.Visible(ctx.PromoCodes.AsNoTracking(), scope);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim().ToUpperInvariant();
            q = q.Where(x => x.Code.Contains(term));
        }

        if (request.IsActive is not null)
            q = q.Where(x => x.IsActive == request.IsActive);

        // Newest first; Id makes the order stable for paging.
        var projectedQuery = q.OrderByDescending(x => x.Id)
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
            });

        return await PageResult<PromoCodeDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}