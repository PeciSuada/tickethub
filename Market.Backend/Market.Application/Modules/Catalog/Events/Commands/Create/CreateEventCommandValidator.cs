namespace Market.Application.Modules.Catalog.Events.Commands.Create;

public sealed class CreateEventCommandValidator : AbstractValidator<CreateEventCommand>
{
    public CreateEventCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Naslov je obavezan.")
            .MaximumLength(EventEntity.Constraints.TitleMaxLength).WithMessage($"Naslov mo\u017ee imati najvi\u0161e {EventEntity.Constraints.TitleMaxLength} znakova.");

        RuleFor(x => x.Description)
            .MaximumLength(EventEntity.Constraints.DescriptionMaxLength).WithMessage($"Opis mo\u017ee imati najvi\u0161e {EventEntity.Constraints.DescriptionMaxLength} znakova.");

        RuleFor(x => x.EventCategoryId)
            .GreaterThan(0).WithMessage("Kategorija je obavezna.");

        RuleFor(x => x.VenueId)
            .GreaterThan(0).WithMessage("Dvorana je obavezna.");

        // A new event must be in the future (an existing event may still be edited after it has started).
        RuleFor(x => x.StartsAtUtc)
            .GreaterThan(_ => DateTime.UtcNow).WithMessage("Po\u010detak doga\u0111aja mora biti u budu\u0107nosti.");

        RuleFor(x => x.EndsAtUtc)
            .GreaterThan(x => x.StartsAtUtc).WithMessage("Kraj doga\u0111aja mora biti nakon po\u010detka.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Status nije ispravan.")
            .NotEqual(EventStatus.Cancelled).WithMessage("Novi doga\u0111aj ne mo\u017ee biti otkazan.");
    }
}