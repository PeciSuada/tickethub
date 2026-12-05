namespace Market.Application.Modules.Sales.Reservations.Commands.Create;

public sealed class CreateReservationCommandValidator : AbstractValidator<CreateReservationCommand>
{
    public CreateReservationCommandValidator()
    {
        RuleFor(x => x.EventId)
            .GreaterThan(0).WithMessage("Doga\u0111aj nije ispravan.");

        RuleFor(x => x.SeatIds)
            .NotEmpty().WithMessage("Izaberite najmanje jedno sjedi\u0161te.");

        RuleForEach(x => x.SeatIds)
            .GreaterThan(0).WithMessage("Sjedi\u0161te nije ispravno.");

        RuleFor(x => x.SeatIds)
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage("Isto sjedi\u0161te je izabrano vi\u0161e puta.");
    }
}