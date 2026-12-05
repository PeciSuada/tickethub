using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Reservations.Queries.GetActive;

public sealed class GetActiveReservationQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetActiveReservationQuery, ReservationDetailsDto?>
{
    public async Task<ReservationDetailsDto?> Handle(GetActiveReservationQuery request, CancellationToken ct)
    {
        int userId = currentUser.UserId
            ?? throw new InvalidOperationException("Korisnik nije prijavljen.");

        var nowUtc = DateTime.UtcNow;

        // Only the own reservation (the buyer comes from the token). An expired one is not "active" any more,
        // even if the release job has not marked it yet.
        int? id = await ctx.Reservations
            .AsNoTracking()
            .Where(r => r.MarketUserId == userId
                && r.EventId == request.EventId
                && r.Status == ReservationStatus.Active
                && r.ExpiresAtUtc > nowUtc)
            .OrderByDescending(r => r.Id)
            .Select(r => (int?)r.Id)
            .FirstOrDefaultAsync(ct);

        if (id is null)
            return null;

        return await ReservationDetailsLoader.LoadAsync(ctx, id.Value, ct);
    }
}