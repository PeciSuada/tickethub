using Market.Application.Modules.Catalog.Events;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Dashboard.Queries.Get;

public sealed class GetDashboardQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetDashboardQuery, DashboardDto>
{
    /// <summary>The newest events are shown (the dashboard is an overview, not a report).</summary>
    private const int MaxEvents = 200;

    public async Task<DashboardDto> Handle(GetDashboardQuery request, CancellationToken ct)
    {
        // Scope: the admin sees all events, everybody else (the organizer) only his own. The organizer comes from the token.
        var scope = ctx.Events.AsNoTracking();
        if (!currentUser.IsAdmin)
        {
            int organizerId = await EventOwnership.GetOrganizerIdAsync(ctx, currentUser, ct);
            scope = scope.Where(e => e.OrganizerId == organizerId);
        }

        // 1) The events (one query).
        var events = await scope
            .OrderByDescending(e => e.StartsAtUtc)
            .ThenBy(e => e.Id)
            .Take(MaxEvents)
            .Select(e => new
            {
                e.Id,
                e.Title,
                e.StartsAtUtc,
                e.Status,
                e.VenueId,
                VenueName = e.Venue.Name,
                OrganizerName = e.Organizer.DisplayName
            })
            .ToListAsync(ct);

        var eventIds = events.Select(e => e.Id).ToList();
        var venueIds = events.Select(e => e.VenueId).Distinct().ToList();

        // 2) Aggregations: every one is a GROUP BY in the database, only one small row per event (or venue) comes back.
        var capacityByVenue = await ctx.Seats
            .AsNoTracking()
            .Where(s => s.IsEnabled && venueIds.Contains(s.Sector.VenueId))
            .GroupBy(s => s.Sector.VenueId)
            .Select(g => new { VenueId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.VenueId, x => x.Count, ct);

        // a sold seat = an active row (a refund sets IsActive to false)
        var soldByEvent = await ctx.OrderSeats
            .AsNoTracking()
            .Where(os => os.IsActive && eventIds.Contains(os.EventId))
            .GroupBy(os => os.EventId)
            .Select(g => new { EventId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.EventId, x => x.Count, ct);

        var usedByEvent = await ctx.Tickets
            .AsNoTracking()
            .Where(t => t.Status == TicketStatus.Used && eventIds.Contains(t.OrderSeat.EventId))
            .GroupBy(t => t.OrderSeat.EventId)
            .Select(g => new { EventId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.EventId, x => x.Count, ct);

        // money comes from the payments (the saved amount in KM): a refunded payment is not revenue any more
        var moneyByEvent = await ctx.Payments
            .AsNoTracking()
            .Where(p => p.Order.EventId != null && eventIds.Contains(p.Order.EventId.Value))
            .GroupBy(p => p.Order.EventId!.Value)
            .Select(g => new
            {
                EventId = g.Key,
                Revenue = g.Sum(p => p.Status == PaymentStatus.Succeeded ? p.AmountBase : 0m),
                Refunded = g.Sum(p => p.Status == PaymentStatus.Refunded ? p.AmountBase : 0m)
            })
            .ToDictionaryAsync(x => x.EventId, ct);

        // 3) Put the small results together.
        var rows = events.Select(e =>
        {
            int capacity = capacityByVenue.GetValueOrDefault(e.VenueId);
            int sold = soldByEvent.GetValueOrDefault(e.Id);
            moneyByEvent.TryGetValue(e.Id, out var money);

            return new DashboardEventDto
            {
                EventId = e.Id,
                Title = e.Title,
                StartsAtUtc = e.StartsAtUtc,
                Status = e.Status,
                VenueName = e.VenueName,
                OrganizerName = e.OrganizerName,
                Capacity = capacity,
                TicketsSold = sold,
                TicketsUsed = usedByEvent.GetValueOrDefault(e.Id),
                OccupancyPercent = DashboardMath.OccupancyPercent(sold, capacity),
                RevenueBase = money?.Revenue ?? 0m,
                RefundedBase = money?.Refunded ?? 0m
            };
        }).ToList();

        int totalCapacity = rows.Sum(r => r.Capacity);
        int totalSold = rows.Sum(r => r.TicketsSold);

        return new DashboardDto
        {
            Events = rows,
            Totals = new DashboardTotalsDto
            {
                EventCount = rows.Count,
                Capacity = totalCapacity,
                TicketsSold = totalSold,
                TicketsUsed = rows.Sum(r => r.TicketsUsed),
                OccupancyPercent = DashboardMath.OccupancyPercent(totalSold, totalCapacity),
                RevenueBase = rows.Sum(r => r.RevenueBase),
                RefundedBase = rows.Sum(r => r.RefundedBase)
            }
        };
    }
}