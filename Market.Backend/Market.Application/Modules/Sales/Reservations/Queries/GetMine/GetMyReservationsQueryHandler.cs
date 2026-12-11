using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Reservations.Queries.GetMine;

public sealed class GetMyReservationsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetMyReservationsQuery, List<ReservationDetailsDto>>
{
    public async Task<List<ReservationDetailsDto>> Handle(GetMyReservationsQuery request, CancellationToken ct)
    {
        int userId = currentUser.UserId
            ?? throw new InvalidOperationException("Korisnik nije prijavljen.");

        var nowUtc = DateTime.UtcNow;

        // Only the own reservations (the buyer comes from the token). An expired one is not listed,
        // even if the release job has not marked it yet.
        var ids = await ctx.Reservations
            .AsNoTracking()
            .Where(r => r.MarketUserId == userId
                && r.Status == ReservationStatus.Active
                && r.ExpiresAtUtc > nowUtc)
            .OrderBy(r => r.ExpiresAtUtc)
            .Select(r => r.Id)
            .ToListAsync(ct);

        // the shape of one reservation is defined in one place (the loader), a buyer has only a few active ones
        var result = new List<ReservationDetailsDto>();
        foreach (var id in ids)
        {
            result.Add(await ReservationDetailsLoader.LoadAsync(ctx, id, ct));
        }

        return result;
    }
}