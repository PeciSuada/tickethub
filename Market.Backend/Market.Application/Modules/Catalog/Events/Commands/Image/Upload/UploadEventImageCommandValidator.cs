namespace Market.Application.Modules.Catalog.Events.Commands.Image.Upload;

public sealed class UploadEventImageCommandValidator : AbstractValidator<UploadEventImageCommand>
{
    /// <summary>
    /// Name of the multipart form field; errors are reported on it so the client can show them next to the file input.
    /// </summary>
    private const string FileFieldName = "File";

    public UploadEventImageCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.Content)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Odaberite sliku.")
            .Must(content => content.Length <= UploadEventImageCommand.MaxFileSizeBytes)
                .WithMessage("Slika mo\u017ee imati najvi\u0161e 2 MB.")
            .OverridePropertyName(FileFieldName);

        RuleFor(x => x.ContentType)
            .Must(IsSupportedContentType)
                .WithMessage("Dozvoljeni formati slike su JPEG, PNG i WEBP.")
            .OverridePropertyName(FileFieldName);

        // The declared type is chosen by the client; the first bytes of the file must confirm it.
        RuleFor(x => x)
            .Must(x => string.Equals(ImageFileSignature.DetectContentType(x.Content), x.ContentType, StringComparison.OrdinalIgnoreCase))
                .WithMessage("Sadr\u017eaj fajla nije ispravna JPEG, PNG ili WEBP slika.")
            .OverridePropertyName(FileFieldName)
            .When(x => x.Content.Length > 0 && IsSupportedContentType(x.ContentType));
    }

    private static bool IsSupportedContentType(string contentType)
    {
        return ImageFileSignature.SupportedContentTypes.Contains(contentType, StringComparer.OrdinalIgnoreCase);
    }
}