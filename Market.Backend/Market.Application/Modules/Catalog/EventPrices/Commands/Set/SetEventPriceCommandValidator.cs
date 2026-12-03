namespace Market.Application.Modules.Catalog.EventPrices.Commands.Set;

public sealed class SetEventPriceCommandValidator : AbstractValidator<SetEventPriceCommand>
{
    public SetEventPriceCommandValidator()
    {
        RuleFor(x => x.EventId).GreaterThan(0);
        RuleFor(x => x.SeatCategoryId).GreaterThan(0);

        RuleFor(x => x.Price)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage("Cijena mora biti ve\u0107a od nule.")
            .LessThanOrEqualTo(EventPriceEntity.Constraints.MaxPrice).WithMessage($"Cijena mo\u017ee biti najvi\u0161e {EventPriceEntity.Constraints.MaxPrice:0} KM.")
            .Must(price => decimal.Round(price, 2) == price).WithMessage("Cijena mo\u017ee imati najvi\u0161e dvije decimale.");
    }
}