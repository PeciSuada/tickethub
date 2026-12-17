namespace Market.Application.Modules.Sales.TicketScans.Queries.ListEvents;

public sealed class ListScanEventsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListScanEventsQuery, List<ScanEventDto>>
{
    public async Task<List<ScanEventDto>> Handle(ListScanEventsQuery request, CancellationToken ct)
    {
        var nowUtc = DateTime.UtcNow;

        // Published events that have not ended yet, the nearest first (the scanner controls the one that is happening now).
        return await ctx.Events
            .AsNoTracking()
            .Where(e => e.Status == EventStatus.Published && e.EndsAtUtc > nowUtc)
            .OrderBy(e => e.StartsAtUtc)
            .ThenBy(e => e.Id)
            .Take(100)
            .Select(e => new ScanEventDto
            {
                Id = e.Id,
                Title = e.Title,
                StartsAtUtc = e.StartsAtUtc,
                VenueName = e.Venue.Name
            })
            .ToListAsync(ct);
    }
}