using Market.Domain.Entities.Finance;

namespace Market.Application.Modules.Sales.Reservations.Queries.GetQuote;

public sealed class GetReservationQuoteQueryValidator : AbstractValidator<GetReservationQuoteQuery>
{
    public GetReservationQuoteQueryValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.Currency)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Valuta je obavezna.")
            .Length(CurrencyEntity.Constraints.CodeLength).WithMessage("Oznaka valute mora imati ta\u010dno 3 slova (npr. EUR).");
    }
}