using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Reservations.Commands.Cancel;

public sealed class CancelReservationCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<CancelReservationCommand, Unit>
{
    public async Task<Unit> Handle(CancelReservationCommand request, CancellationToken ct)
    {
        int userId = currentUser.UserId
            ?? throw new InvalidOperationException("Korisnik nije prijavljen.");

        // Found together with the buyer id: somebody else's reservation looks like a missing one (404).
        var reservation = await ctx.Reservations
            .Include(r => r.Seats)
            .FirstOrDefaultAsync(r => r.Id == request.Id && r.MarketUserId == userId, ct);

        if (reservation is null)
            throw new MarketNotFoundException($"Rezervacija (ID={request.Id}) nije prona\u0111ena.");

        if (reservation.Status != ReservationStatus.Active || reservation.ExpiresAtUtc <= DateTime.UtcNow)
            throw new MarketConflictException("Rezervacija vi\u0161e nije aktivna.");

        reservation.Status = ReservationStatus.Cancelled;
        foreach (var seat in reservation.Seats)
            seat.IsActive = false;

        await ctx.SaveChangesAsync(ct);
        return Unit.Value;
    }
}