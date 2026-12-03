namespace Market.Application.Modules.Catalog.Events.Commands.Image.Upload;

public sealed class UploadEventImageCommandDto
{
    /// <summary>
    /// Relative URL of the stored image, e.g. <c>/uploads/events/{guid}.webp</c>.
    /// </summary>
    public required string ImageUrl { get; init; }
}