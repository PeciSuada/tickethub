using Market.Application.Modules.Catalog.Events;
using Market.Application.Modules.Settings;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Reservations.Commands.Create;

public sealed class CreateReservationCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<CreateReservationCommand, ReservationDetailsDto>
{
    public async Task<ReservationDetailsDto> Handle(CreateReservationCommand request, CancellationToken ct)
    {
        int userId = currentUser.UserId
            ?? throw new InvalidOperationException("Korisnik nije prijavljen.");

        var nowUtc = DateTime.UtcNow;

        // 1) Free the seats of reservations that ran out of time, so they do not block this one.
        await ReservationExpiry.ReleaseExpiredAsync(ctx, nowUtc, request.EventId, ct);

        // 2) Same visibility rule as the public list: only a published event that has not ended can be reserved.
        var ev = await ctx.Events
            .AsNoTracking()
            .Where(x => x.Id == request.EventId && x.Status == EventStatus.Published && x.EndsAtUtc > nowUtc)
            .Select(x => new { x.Id, x.VenueId })
            .FirstOrDefaultAsync(ct);

        if (ev is null)
            throw new MarketNotFoundException($"Doga\u0111aj (ID={request.EventId}) nije prona\u0111en.");

        // 3) The limit and the duration come from the settings (admin screen), not from the code.
        var settings = await AppSettingsReader.GetAsync(ctx, ct);

        if (request.SeatIds.Count > settings.MaxSeatsPerReservation)
            throw new MarketConflictException(
                $"U jednoj rezervaciji mo\u017eete izabrati najvi\u0161e {settings.MaxSeatsPerReservation} sjedi\u0161ta.");

        // 4) One active reservation per buyer and event (otherwise one buyer could hold the whole hall).
        bool hasActive = await ctx.Reservations.AnyAsync(r =>
            r.MarketUserId == userId
            && r.EventId == ev.Id
            && r.Status == ReservationStatus.Active
            && r.ExpiresAtUtc > nowUtc, ct);

        if (hasActive)
            throw new MarketConflictException(
                "Ve\u0107 imate aktivnu rezervaciju za ovaj doga\u0111aj. Otka\u017eite je ili je zavr\u0161ite.");

        // 5) The seats must belong to the venue of the event and be enabled.
        var seats = await ctx.Seats
            .AsNoTracking()
            .Where(s => request.SeatIds.Contains(s.Id)
                && s.IsEnabled
                && s.Sector.IsEnabled
                && s.Sector.VenueId == ev.VenueId)
            .Select(s => new { s.Id, s.SeatCategoryId })
            .ToListAsync(ct);

        if (seats.Count != request.SeatIds.Count)
            throw new MarketNotFoundException(
                "Neko od izabranih sjedi\u0161ta ne postoji u dvorani ovog doga\u0111aja ili je onemogu\u0107eno.");

        // 6) Every seat needs a price (seat category -> price list of the event), the price is copied into the reservation.
        var prices = await ctx.EventPrices
            .AsNoTracking()
            .Where(p => p.EventId == ev.Id)
            .ToDictionaryAsync(p => p.SeatCategoryId, p => p.Price, ct);

        if (seats.Any(s => !prices.ContainsKey(s.SeatCategoryId)))
            throw new MarketConflictException("Za neko od izabranih sjedi\u0161ta cijena nije odre\u0111ena.");

        // 7) Friendly check. The real guarantee is the unique index in the database (see below).
        var taken = await SeatAvailability.GetTakenSeatIdsAsync(ctx, ev.Id, ct);
        if (seats.Any(s => taken.Contains(s.Id)))
            throw new MarketConflictException(
                "Neko od izabranih sjedi\u0161ta je ve\u0107 zauzeto. Osvje\u017eite prikaz i izaberite druga.");

        var reservation = new ReservationEntity
        {
            MarketUserId = userId,
            EventId = ev.Id,
            Status = ReservationStatus.Active,
            ExpiresAtUtc = nowUtc.AddMinutes(settings.ReservationDurationMinutes),
            CreatedAtUtc = nowUtc,
            Seats = seats.Select(s => new ReservationSeatEntity
            {
                EventId = ev.Id,
                SeatId = s.Id,
                Price = prices[s.SeatCategoryId],
                IsActive = true,
                CreatedAtUtc = nowUtc
            }).ToList()
        };

        ctx.Reservations.Add(reservation);

        try
        {
            // One SaveChanges is one database transaction: either the reservation and all its seats are saved, or nothing.
            await ctx.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // Somebody else reserved the same seat between the check above and this insert
            // (the unique index on active seats of an event rejected the row).
            throw new MarketConflictException(
                "Neko je upravo rezervisao jedno od izabranih sjedi\u0161ta. Osvje\u017eite prikaz i izaberite druga.");
        }

        return await ReservationDetailsLoader.LoadAsync(ctx, reservation.Id, ct);
    }
}