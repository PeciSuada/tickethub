using Market.Application.Modules.Settings;

namespace Market.Application.Modules.Catalog.Events.Queries.GetPublicDetails;

public sealed class GetPublicEventDetailsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetPublicEventDetailsQuery, GetPublicEventDetailsQueryDto>
{
    public async Task<GetPublicEventDetailsQueryDto> Handle(GetPublicEventDetailsQuery request, CancellationToken ct)
    {
        var nowUtc = DateTime.UtcNow;

        // Same visibility rule as the public list: a draft, cancelled or finished event is "not found" for buyers.
        var ev = await ctx.Events
            .AsNoTracking()
            .Where(x => x.Id == request.Id && x.Status == EventStatus.Published && x.EndsAtUtc > nowUtc)
            .Select(x => new
            {
                x.Id,
                x.Title,
                x.Description,
                x.StartsAtUtc,
                x.EndsAtUtc,
                x.ImageUrl,
                x.VenueId,
                EventCategoryName = x.EventCategory.Name,
                VenueName = x.Venue.Name,
                VenueAddress = x.Venue.Address,
                CityName = x.Venue.City.Name,
                OrganizerName = x.Organizer.DisplayName
            })
            .FirstOrDefaultAsync(ct);

        if (ev is null)
            throw new MarketNotFoundException($"Doga\u0111aj (ID={request.Id}) nije prona\u0111en.");

        var prices = await ctx.EventPrices
            .AsNoTracking()
            .Where(p => p.EventId == ev.Id)
            .ToDictionaryAsync(p => p.SeatCategoryId, p => p.Price, ct);

        // The seats come from the venue of the event; a disabled seat or sector is not offered.
        var seats = await ctx.Seats
            .AsNoTracking()
            .Where(s => s.IsEnabled && s.Sector.IsEnabled && s.Sector.VenueId == ev.VenueId)
            .OrderBy(s => s.Sector.Name)
            .ThenBy(s => s.SectorId)
            .ThenBy(s => s.RowLabel.Length)   // "2" before "10"
            .ThenBy(s => s.RowLabel)
            .ThenBy(s => s.Number)
            .ThenBy(s => s.Id)
            .Select(s => new
            {
                s.Id,
                s.SectorId,
                SectorName = s.Sector.Name,
                s.RowLabel,
                s.Number,
                s.SeatCategoryId,
                CategoryName = s.SeatCategory.Name,
                s.SeatCategory.ColorHex
            })
            .ToListAsync(ct);

        var taken = await SeatAvailability.GetTakenSeatIdsAsync(ctx, ev.Id, ct);
        var settings = await AppSettingsReader.GetAsync(ctx, ct);

        var sectors = seats
            .GroupBy(s => s.SectorId)
            .Select(g => new PublicEventSectorDto
            {
                Id = g.Key,
                Name = g.First().SectorName,
                Seats = g.Select(s => new PublicEventSeatDto
                {
                    Id = s.Id,
                    RowLabel = s.RowLabel,
                    Number = s.Number,
                    SeatCategoryId = s.SeatCategoryId,
                    Price = prices.TryGetValue(s.SeatCategoryId, out var price) ? price : null,
                    IsTaken = taken.Contains(s.Id)
                }).ToList()
            })
            .ToList();

        // Legend: only categories that have a price for this event (the others cannot be bought).
        var categories = seats
            .Where(s => prices.ContainsKey(s.SeatCategoryId))
            .GroupBy(s => new { s.SeatCategoryId, s.CategoryName, s.ColorHex })
            .Select(g => new PublicEventSeatCategoryDto
            {
                SeatCategoryId = g.Key.SeatCategoryId,
                Name = g.Key.CategoryName,
                ColorHex = g.Key.ColorHex,
                Price = prices[g.Key.SeatCategoryId]
            })
            .OrderBy(c => c.Price)
            .ThenBy(c => c.Name)
            .ToList();

        return new GetPublicEventDetailsQueryDto
        {
            Id = ev.Id,
            Title = ev.Title,
            Description = ev.Description,
            StartsAtUtc = ev.StartsAtUtc,
            EndsAtUtc = ev.EndsAtUtc,
            EventCategoryName = ev.EventCategoryName,
            VenueName = ev.VenueName,
            VenueAddress = ev.VenueAddress,
            CityName = ev.CityName,
            OrganizerName = ev.OrganizerName,
            ImageUrl = ev.ImageUrl,
            MaxSeatsPerSelection = settings.MaxSeatsPerReservation,
            Categories = categories,
            Sectors = sectors
        };
    }
}