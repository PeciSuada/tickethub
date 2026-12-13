namespace Market.Application.Modules.Sales.PromoCodes.Commands.Delete;

public sealed class DeletePromoCodeCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<DeletePromoCodeCommand, Unit>
{
    public async Task<Unit> Handle(DeletePromoCodeCommand request, CancellationToken ct)
    {
        var scope = await PromoCodeScope.GetOrganizerScopeAsync(ctx, currentUser, ct);

        var entity = await PromoCodeScope.Visible(ctx.PromoCodes, scope)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
            throw new MarketNotFoundException($"Promo kod (ID={request.Id}) nije prona\u0111en.");

        // Soft delete (see DatabaseContext.ApplyAuditAndSoftDelete): old orders keep what they stored.
        ctx.PromoCodes.Remove(entity);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}