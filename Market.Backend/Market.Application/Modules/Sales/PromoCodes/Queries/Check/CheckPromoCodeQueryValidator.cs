using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.PromoCodes.Queries.Check;

public sealed class CheckPromoCodeQueryValidator : AbstractValidator<CheckPromoCodeQuery>
{
    public CheckPromoCodeQueryValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Kod je obavezan.")
            .MaximumLength(PromoCodeEntity.Constraints.CodeMaxLength).WithMessage("Kod je predug.");

        RuleFor(x => x.EventId).GreaterThan(0);
    }
}