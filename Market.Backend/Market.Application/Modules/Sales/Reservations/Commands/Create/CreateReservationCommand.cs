namespace Market.Application.Modules.Sales.Reservations.Commands.Create;

/// <summary>
/// The logged-in buyer holds the chosen seats of an event. The buyer comes from the token, not from the request.
/// </summary>
public sealed class CreateReservationCommand : IRequest<ReservationDetailsDto>
{
    public int EventId { get; set; }
    public List<int> SeatIds { get; set; } = [];
}