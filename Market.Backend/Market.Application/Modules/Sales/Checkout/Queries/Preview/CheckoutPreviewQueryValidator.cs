using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Checkout.Queries.Preview;

public sealed class CheckoutPreviewQueryValidator : AbstractValidator<CheckoutPreviewQuery>
{
    public CheckoutPreviewQueryValidator()
    {
        RuleFor(x => x.ReservationId).GreaterThan(0);

        RuleFor(x => x.Currency)
            .MaximumLength(10).WithMessage("Oznaka valute je preduga.");

        RuleFor(x => x.PromoCode)
            .MaximumLength(PromoCodeEntity.Constraints.CodeMaxLength).WithMessage("Promo kod je predug.");
    }
}