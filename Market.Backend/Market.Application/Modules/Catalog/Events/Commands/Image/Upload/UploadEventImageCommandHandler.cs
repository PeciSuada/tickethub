namespace Market.Application.Modules.Catalog.Events.Commands.Image.Upload;

public sealed class UploadEventImageCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser, IFileStorage fileStorage)
    : IRequestHandler<UploadEventImageCommand, UploadEventImageCommandDto>
{
    /// <summary>
    /// Sub-folder of the uploads root for event images (served as /uploads/events/...).
    /// </summary>
    private const string EventImagesFolder = "events";

    public async Task<UploadEventImageCommandDto> Handle(UploadEventImageCommand request, CancellationToken ct)
    {
        // Size, type and file signature are checked by UploadEventImageCommandValidator.
        int organizerId = await EventOwnership.GetOrganizerIdAsync(ctx, currentUser, ct);
        var entity = await EventOwnership.GetOwnedEventAsync(ctx, request.Id, organizerId, ct);

        // The extension comes from the detected signature, never from the client's file name.
        var contentType = ImageFileSignature.DetectContentType(request.Content)!;
        var extension = ImageFileSignature.GetFileExtension(contentType);

        string newImageUrl;
        await using (var content = new MemoryStream(request.Content, writable: false))
        {
            newImageUrl = await fileStorage.SaveAsync(content, EventImagesFolder, extension, ct);
        }

        var oldImageUrl = entity.ImageUrl;
        entity.ImageUrl = newImageUrl;

        try
        {
            await ctx.SaveChangesAsync(ct);
        }
        catch
        {
            // The database still points to the old image, so the new file would be orphaned.
            await fileStorage.DeleteAsync(newImageUrl, CancellationToken.None);
            throw;
        }

        // The old file is deleted only after the database points to the new one.
        if (oldImageUrl is not null)
            await fileStorage.DeleteAsync(oldImageUrl, ct);

        return new UploadEventImageCommandDto { ImageUrl = newImageUrl };
    }
}