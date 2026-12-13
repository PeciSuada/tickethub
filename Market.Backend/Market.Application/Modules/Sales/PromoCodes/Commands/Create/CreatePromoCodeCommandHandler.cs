using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.PromoCodes.Commands.Create;

public sealed class CreatePromoCodeCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<CreatePromoCodeCommand, int>
{
    public async Task<int> Handle(CreatePromoCodeCommand request, CancellationToken ct)
    {
        var scope = await PromoCodeScope.GetOrganizerScopeAsync(ctx, currentUser, ct);
        await PromoCodeScope.EnsureEventAllowedAsync(ctx, request.EventId, scope, ct);

        var code = PromoCodeRules.Normalize(request.Code);

        // The code is unique (also guarded by a unique index).
        bool exists = await ctx.PromoCodes.AnyAsync(x => x.Code == code, ct);
        if (exists)
            throw new MarketConflictException($"Promo kod {code} ve\u0107 postoji.");

        var entity = new PromoCodeEntity
        {
            Code = code,
            DiscountPercent = request.DiscountPercent,
            ValidFromUtc = request.ValidFromUtc,
            ValidToUtc = request.ValidToUtc,
            MaxUses = request.MaxUses,
            IsActive = request.IsActive,
            EventId = request.EventId,
            // an organizer owns his codes; a code of the admin has no owner
            OrganizerId = scope
        };

        ctx.PromoCodes.Add(entity);
        await ctx.SaveChangesAsync(ct);

        return entity.Id;
    }
}