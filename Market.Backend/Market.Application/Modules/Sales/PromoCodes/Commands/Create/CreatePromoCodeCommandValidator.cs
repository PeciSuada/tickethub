using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.PromoCodes.Commands.Create;

public sealed class CreatePromoCodeCommandValidator : AbstractValidator<CreatePromoCodeCommand>
{
    public CreatePromoCodeCommandValidator()
    {
        // Only the request itself is checked here; rules that need the database are in the handler.
        RuleFor(x => x.Code)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Kod je obavezan.")
            .Length(PromoCodeEntity.Constraints.CodeMinLength, PromoCodeEntity.Constraints.CodeMaxLength)
                .WithMessage($"Kod mora imati {PromoCodeEntity.Constraints.CodeMinLength} do {PromoCodeEntity.Constraints.CodeMaxLength} znakova.")
            .Matches(PromoCodeEntity.Constraints.CodePattern).WithMessage("Kod mo\u017ee sadr\u017eavati samo slova, brojeve, - i _.");

        RuleFor(x => x.DiscountPercent)
            .InclusiveBetween(PromoCodeEntity.Constraints.DiscountMin, PromoCodeEntity.Constraints.DiscountMax)
                .WithMessage($"Popust mora biti izme\u0111u {PromoCodeEntity.Constraints.DiscountMin} i {PromoCodeEntity.Constraints.DiscountMax} posto.");

        RuleFor(x => x.MaxUses)
            .InclusiveBetween(1, PromoCodeEntity.Constraints.MaxUsesMax)
                .WithMessage("Najve\u0107i broj upotreba mora biti pozitivan broj.")
            .When(x => x.MaxUses is not null);

        RuleFor(x => x.ValidToUtc)
            .GreaterThanOrEqualTo(x => x.ValidFromUtc).WithMessage("Kraj va\u017eenja mora biti nakon po\u010detka.")
            .When(x => x.ValidFromUtc is not null && x.ValidToUtc is not null);
    }
}