namespace Market.Application.Modules.Organizers.Commands.UpdateMine;

public sealed class UpdateMyOrganizerProfileCommandValidator : AbstractValidator<UpdateMyOrganizerProfileCommand>
{
    public UpdateMyOrganizerProfileCommandValidator()
    {
        RuleFor(x => x.DisplayName)
            .NotEmpty().WithMessage("Naziv je obavezan.")
            .MaximumLength(OrganizerEntity.Constraints.DisplayNameMaxLength).WithMessage($"Naziv mo\u017ee imati najvi\u0161e {OrganizerEntity.Constraints.DisplayNameMaxLength} znakova.");

        RuleFor(x => x.Description)
            .MaximumLength(OrganizerEntity.Constraints.DescriptionMaxLength).WithMessage($"Opis mo\u017ee imati najvi\u0161e {OrganizerEntity.Constraints.DescriptionMaxLength} znakova.");

        RuleFor(x => x.ContactEmail)
            .MaximumLength(OrganizerEntity.Constraints.ContactEmailMaxLength).WithMessage($"Email mo\u017ee imati najvi\u0161e {OrganizerEntity.Constraints.ContactEmailMaxLength} znakova.")
            .EmailAddress().WithMessage("Email nije ispravan.")
            .When(x => !string.IsNullOrWhiteSpace(x.ContactEmail));

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(OrganizerEntity.Constraints.PhoneNumberMaxLength).WithMessage($"Telefon mo\u017ee imati najvi\u0161e {OrganizerEntity.Constraints.PhoneNumberMaxLength} znakova.")
            .Matches(@"^[0-9+()\-\s/]+$").WithMessage("Telefon mo\u017ee sadr\u017eavati samo cifre, razmake i znakove + ( ) - /.")
            .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));

        RuleFor(x => x.WebsiteUrl)
            .MaximumLength(OrganizerEntity.Constraints.WebsiteUrlMaxLength).WithMessage($"Web adresa mo\u017ee imati najvi\u0161e {OrganizerEntity.Constraints.WebsiteUrlMaxLength} znakova.")
            .Must(BeHttpUrl).WithMessage("Web adresa mora po\u010deti sa http:// ili https://.")
            .When(x => !string.IsNullOrWhiteSpace(x.WebsiteUrl));
    }

    private static bool BeHttpUrl(string? value) =>
        Uri.TryCreate(value?.Trim(), UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
}