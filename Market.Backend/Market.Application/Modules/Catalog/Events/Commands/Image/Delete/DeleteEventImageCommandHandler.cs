namespace Market.Application.Modules.Catalog.Events.Commands.Image.Delete;

public sealed class DeleteEventImageCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser, IFileStorage fileStorage)
    : IRequestHandler<DeleteEventImageCommand, Unit>
{
    public async Task<Unit> Handle(DeleteEventImageCommand request, CancellationToken ct)
    {
        int organizerId = await EventOwnership.GetOrganizerIdAsync(ctx, currentUser, ct);
        var entity = await EventOwnership.GetOwnedEventAsync(ctx, request.Id, organizerId, ct);

        // Idempotent: an event without an image stays as it is.
        if (entity.ImageUrl is null)
            return Unit.Value;

        var oldImageUrl = entity.ImageUrl;
        entity.ImageUrl = null;
        await ctx.SaveChangesAsync(ct);

        // The file is deleted only after the database no longer points to it.
        await fileStorage.DeleteAsync(oldImageUrl, ct);

        return Unit.Value;
    }
}