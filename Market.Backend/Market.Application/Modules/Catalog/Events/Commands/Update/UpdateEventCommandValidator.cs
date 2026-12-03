namespace Market.Application.Modules.Catalog.Events.Commands.Update;

public sealed class UpdateEventCommandValidator : AbstractValidator<UpdateEventCommand>
{
    public UpdateEventCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Naslov je obavezan.")
            .MaximumLength(EventEntity.Constraints.TitleMaxLength).WithMessage($"Naslov mo\u017ee imati najvi\u0161e {EventEntity.Constraints.TitleMaxLength} znakova.");

        RuleFor(x => x.Description)
            .MaximumLength(EventEntity.Constraints.DescriptionMaxLength).WithMessage($"Opis mo\u017ee imati najvi\u0161e {EventEntity.Constraints.DescriptionMaxLength} znakova.");

        RuleFor(x => x.EventCategoryId)
            .GreaterThan(0).WithMessage("Kategorija je obavezna.");

        RuleFor(x => x.VenueId)
            .GreaterThan(0).WithMessage("Dvorana je obavezna.");

        RuleFor(x => x.EndsAtUtc)
            .GreaterThan(x => x.StartsAtUtc).WithMessage("Kraj doga\u0111aja mora biti nakon po\u010detka.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Status nije ispravan.");
    }
}