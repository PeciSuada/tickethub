using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Checkout.Commands.Pay;

public sealed class PayReservationCommandValidator : AbstractValidator<PayReservationCommand>
{
    public PayReservationCommandValidator()
    {
        RuleFor(x => x.ReservationId).GreaterThan(0);

        RuleFor(x => x.Currency)
            .MaximumLength(10).WithMessage("Oznaka valute je preduga.");

        RuleFor(x => x.PromoCode)
            .MaximumLength(PromoCodeEntity.Constraints.CodeMaxLength).WithMessage("Promo kod je predug.");

        RuleFor(x => x.CardNumber)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Broj kartice je obavezan.")
            .Must(IsValidCardNumber).WithMessage("Broj kartice nije ispravan.");

        RuleFor(x => x.ExpectedAmount)
            .GreaterThan(0m).When(x => x.ExpectedAmount is not null)
            .WithMessage("O\u010dekivani iznos mora biti ve\u0107i od nule.");

        RuleFor(x => x.CardHolder)
            .NotEmpty().WithMessage("Ime na kartici je obavezno.")
            .MaximumLength(100).WithMessage("Ime na kartici je predugo.");
    }

    /// <summary>
    /// 13 to 19 digits (spaces and dashes are allowed) and a correct check digit (Luhn algorithm).
    /// </summary>
    private static bool IsValidCardNumber(string value)
    {
        var digits = value.Where(c => c != ' ' && c != '-').ToArray();
        if (digits.Length is < 13 or > 19 || digits.Any(c => c < '0' || c > '9'))
            return false;

        int sum = 0;
        bool doubleIt = false;
        for (int i = digits.Length - 1; i >= 0; i--)
        {
            int d = digits[i] - '0';
            if (doubleIt)
            {
                d *= 2;
                if (d > 9) d -= 9;
            }
            sum += d;
            doubleIt = !doubleIt;
        }

        return sum % 10 == 0;
    }
}