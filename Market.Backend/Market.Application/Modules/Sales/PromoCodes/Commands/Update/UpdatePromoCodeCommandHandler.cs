namespace Market.Application.Modules.Sales.PromoCodes.Commands.Update;

public sealed class UpdatePromoCodeCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<UpdatePromoCodeCommand, Unit>
{
    public async Task<Unit> Handle(UpdatePromoCodeCommand request, CancellationToken ct)
    {
        var scope = await PromoCodeScope.GetOrganizerScopeAsync(ctx, currentUser, ct);

        // Found by id AND owner: a code of another organizer is "not found".
        var entity = await PromoCodeScope.Visible(ctx.PromoCodes, scope)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
            throw new MarketNotFoundException($"Promo kod (ID={request.Id}) nije prona\u0111en.");

        if (entity.EventId != request.EventId)
            await PromoCodeScope.EnsureEventAllowedAsync(ctx, request.EventId, scope, ct);

        var code = PromoCodeRules.Normalize(request.Code);

        bool exists = await ctx.PromoCodes.AnyAsync(x => x.Code == code && x.Id != entity.Id, ct);
        if (exists)
            throw new MarketConflictException($"Promo kod {code} ve\u0107 postoji.");

        // The limit cannot go below the number of uses that already happened.
        if (request.MaxUses is { } max && max < entity.UsedCount)
            throw new MarketConflictException($"Kod je ve\u0107 upotrijebljen {entity.UsedCount} puta, pa najve\u0107i broj upotreba ne mo\u017ee biti manji.");

        entity.Code = code;
        entity.DiscountPercent = request.DiscountPercent;
        entity.ValidFromUtc = request.ValidFromUtc;
        entity.ValidToUtc = request.ValidToUtc;
        entity.MaxUses = request.MaxUses;
        entity.IsActive = request.IsActive;
        entity.EventId = request.EventId;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}