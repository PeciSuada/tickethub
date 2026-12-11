namespace Market.Application.Modules.Sales.Reservations.Queries.GetMine;

/// <summary>
/// All active reservations of the logged-in buyer (every event), the one that runs out first is first.
/// </summary>
public sealed class GetMyReservationsQuery : IRequest<List<ReservationDetailsDto>>
{
}