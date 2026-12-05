namespace Market.Application.Modules.Sales.Reservations;

/// <summary>
/// A reservation with its seats (what the buyer sees after reserving).
/// </summary>
public sealed class ReservationDetailsDto
{
    public required int Id { get; init; }
    public required int EventId { get; init; }
    public required string EventTitle { get; init; }

    /// <summary>
    /// When the seats are released (UTC). The page counts down to this moment.
    /// </summary>
    public required DateTime ExpiresAtUtc { get; init; }

    public required List<ReservationSeatDto> Seats { get; init; }

    /// <summary>
    /// Sum of the seat prices in KM.
    /// </summary>
    public required decimal TotalPrice { get; init; }
}

public sealed class ReservationSeatDto
{
    public required int SeatId { get; init; }
    public required string SectorName { get; init; }
    public required string RowLabel { get; init; }
    public required int Number { get; init; }

    /// <summary>
    /// Price in KM at the moment of the reservation.
    /// </summary>
    public required decimal Price { get; init; }
}