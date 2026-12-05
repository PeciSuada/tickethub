namespace Market.Application.Modules.Sales.Reservations;

/// <summary>
/// Reads one reservation as <see cref="ReservationDetailsDto"/>. Shared by "reserve" (returns what was created)
/// and "my active reservation", so the shape of the answer is defined in one place.
/// </summary>
internal static class ReservationDetailsLoader
{
    public static async Task<ReservationDetailsDto> LoadAsync(IAppDbContext ctx, int reservationId, CancellationToken ct)
    {
        var result = await ctx.Reservations
            .AsNoTracking()
            .Where(r => r.Id == reservationId)
            .Select(r => new ReservationDetailsDto
            {
                Id = r.Id,
                EventId = r.EventId,
                EventTitle = r.Event.Title,
                ExpiresAtUtc = r.ExpiresAtUtc,
                Seats = r.Seats
                    .OrderBy(s => s.Seat.Sector.Name)
                    .ThenBy(s => s.Seat.RowLabel.Length)   // "2" before "10"
                    .ThenBy(s => s.Seat.RowLabel)
                    .ThenBy(s => s.Seat.Number)
                    .Select(s => new ReservationSeatDto
                    {
                        SeatId = s.SeatId,
                        SectorName = s.Seat.Sector.Name,
                        RowLabel = s.Seat.RowLabel,
                        Number = s.Seat.Number,
                        Price = s.Price
                    })
                    .ToList(),
                TotalPrice = r.Seats.Sum(s => s.Price)
            })
            .FirstOrDefaultAsync(ct);

        return result ?? throw new MarketNotFoundException($"Rezervacija (ID={reservationId}) nije prona\u0111ena.");
    }
}