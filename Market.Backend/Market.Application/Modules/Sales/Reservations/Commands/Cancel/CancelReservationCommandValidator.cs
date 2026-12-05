namespace Market.Application.Modules.Sales.Reservations.Commands.Cancel;

public sealed class CancelReservationCommandValidator : AbstractValidator<CancelReservationCommand>
{
    public CancelReservationCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}