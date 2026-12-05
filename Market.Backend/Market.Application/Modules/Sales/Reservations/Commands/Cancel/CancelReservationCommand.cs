namespace Market.Application.Modules.Sales.Reservations.Commands.Cancel;

/// <summary>
/// The buyer gives up his active reservation, the seats are free at once.
/// </summary>
public sealed class CancelReservationCommand : IRequest<Unit>
{
    public int Id { get; set; }
}