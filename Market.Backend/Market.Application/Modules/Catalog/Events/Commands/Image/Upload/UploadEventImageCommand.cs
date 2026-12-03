namespace Market.Application.Modules.Catalog.Events.Commands.Image.Upload;

/// <summary>
/// Uploads (or replaces) the poster of an event of the logged-in organizer.
/// The controller copies the IFormFile into plain bytes, so the Application layer does not depend on ASP.NET Core.
/// </summary>
public sealed class UploadEventImageCommand : IRequest<UploadEventImageCommandDto>
{
    /// <summary>
    /// Largest accepted image: 2 MB.
    /// </summary>
    public const int MaxFileSizeBytes = 2 * 1024 * 1024;

    /// <summary>
    /// Request size limit for the upload endpoint: the image plus multipart headers and boundaries.
    /// </summary>
    public const int MaxRequestSizeBytes = MaxFileSizeBytes + 64 * 1024;

    /// <summary>
    /// Event identifier (from the route).
    /// </summary>
    public int Id { get; set; }

    public byte[] Content { get; init; } = [];

    /// <summary>
    /// Content type declared by the client (e.g. "image/png"); it must match the file signature.
    /// </summary>
    public string ContentType { get; init; } = string.Empty;
}