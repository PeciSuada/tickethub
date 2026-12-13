using Market.Application.Modules.Settings;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Reservations.Queries.GetQuote;

public sealed class GetReservationQuoteQueryHandler(
    IAppDbContext ctx, IAppCurrentUser currentUser, ICurrencyConverter converter)
    : IRequestHandler<GetReservationQuoteQuery, ReservationQuoteDto>
{
    public async Task<ReservationQuoteDto> Handle(GetReservationQuoteQuery request, CancellationToken ct)
    {
        int userId = currentUser.UserId
            ?? throw new InvalidOperationException("Korisnik nije prijavljen.");

        var nowUtc = DateTime.UtcNow;

        // Only the own, still active reservation (the buyer comes from the token, so a foreign id gives 404).
        bool own = await ctx.Reservations
            .AsNoTracking()
            .AnyAsync(r => r.Id == request.Id
                && r.MarketUserId == userId
                && r.Status == ReservationStatus.Active
                && r.ExpiresAtUtc > nowUtc, ct);

        if (!own)
            throw new MarketNotFoundException($"Rezervacija (ID={request.Id}) nije prona\u0111ena.");

        // The prices of the seats are stored in the base currency (KM) when the seats are reserved.
        decimal totalBase = await ctx.ReservationSeats
            .AsNoTracking()
            .Where(s => s.ReservationId == request.Id)
            .SumAsync(s => s.Price, ct);

        // The base currency comes from the settings, not from a constant in the code.
        var settings = await AppSettingsReader.GetAsync(ctx, ct);

        // Unknown or disabled currency -> 404, currency without a rate -> 409 (thrown by the converter).
        var converted = await converter.ConvertAsync(totalBase, settings.BaseCurrency, request.Currency, null, ct);

        return new ReservationQuoteDto
        {
            ReservationId = request.Id,
            BaseCurrency = converted.From,
            TotalBase = totalBase,
            Currency = converted.To,
            TotalConverted = converted.ConvertedAmount,
            CurrencyRateToBase = converted.ToRateToBase,
            RateDateUtc = converted.RateDateUtc
        };
    }
}