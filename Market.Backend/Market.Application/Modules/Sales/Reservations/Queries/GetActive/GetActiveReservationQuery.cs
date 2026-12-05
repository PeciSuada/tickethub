namespace Market.Application.Modules.Sales.Reservations.Queries.GetActive;

/// <summary>
/// The active reservation of the logged-in buyer for an event (null when there is none).
/// </summary>
public sealed class GetActiveReservationQuery : IRequest<ReservationDetailsDto?>
{
    public int EventId { get; set; }
}