namespace Market.Application.Modules.Catalog.Events.Commands.Delete;

public sealed class DeleteEventCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<DeleteEventCommand, Unit>
{
    public async Task<Unit> Handle(DeleteEventCommand request, CancellationToken ct)
    {
        int organizerId = await EventOwnership.GetOrganizerIdAsync(ctx, currentUser, ct);
        var entity = await EventOwnership.GetOwnedEventAsync(ctx, request.Id, organizerId, ct);

        // Only a draft can be deleted. A published event may already be known to buyers: it is cancelled instead.
        if (entity.Status != EventStatus.Draft)
            throw new MarketConflictException("Obrisati se mo\u017ee samo doga\u0111aj u statusu nacrta. Objavljeni doga\u0111aj otka\u017eite.");

        // Soft delete (BaseEntity): the row stays in the database with IsDeleted = 1.
        ctx.Events.Remove(entity);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}