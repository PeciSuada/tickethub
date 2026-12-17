using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.TicketScans.Commands.Validate;

public sealed class ValidateTicketCommandValidator : AbstractValidator<ValidateTicketCommand>
{
    public ValidateTicketCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Kod karte je obavezan.")
            .MaximumLength(TicketEntity.Constraints.CodeLength).WithMessage("Kod karte je predug.");

        RuleFor(x => x.EventId)
            .GreaterThan(0).WithMessage("Doga\u0111aj je obavezan.");
    }
}