namespace Market.Application.Modules.Sales.Reservations.Queries.GetActive;

public sealed class GetActiveReservationQueryValidator : AbstractValidator<GetActiveReservationQuery>
{
    public GetActiveReservationQueryValidator()
    {
        RuleFor(x => x.EventId).GreaterThan(0);
    }
}