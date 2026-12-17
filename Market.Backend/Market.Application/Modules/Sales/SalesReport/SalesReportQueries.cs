using Market.Application.Modules.Catalog.Events;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.SalesReport;

/// <summary>
/// The filter and the grouping of the report in one place: the list, the totals and the CSV export must always agree.
/// </summary>
internal static class SalesReportQueries
{
    /// <summary>
    /// The payments of ticket orders that match the filter. The admin sees all events, everybody else only the events of the
    /// organizer from the token. The period is the payment date; "to" is included (the whole day).
    /// </summary>
    public static async Task<IQueryable<PaymentEntity>> FilteredPaymentsAsync(
        IAppDbContext ctx, IAppCurrentUser currentUser, DateTime? from, DateTime? to, string? search, CancellationToken ct)
    {
        var q = ctx.Payments.AsNoTracking().Where(p => p.Order.EventId != null);

        if (!currentUser.IsAdmin)
        {
            int organizerId = await EventOwnership.GetOrganizerIdAsync(ctx, currentUser, ct);
            q = q.Where(p => p.Order.Event!.OrganizerId == organizerId);
        }

        if (from is not null)
        {
            var start = from.Value.Date;
            q = q.Where(p => p.PaidAtUtc >= start);
        }

        if (to is not null)
        {
            var endExclusive = to.Value.Date.AddDays(1);
            q = q.Where(p => p.PaidAtUtc < endExclusive);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            q = q.Where(p => p.Order.Event!.Title.Contains(term));
        }

        return q;
    }

    /// <summary>One row per event: GROUP BY in the database, the newest events first.</summary>
    public static IQueryable<SalesReportRowDto> GroupByEvent(IQueryable<PaymentEntity> payments)
    {
        return payments
            .GroupBy(p => new
            {
                EventId = p.Order.EventId!.Value,
                p.Order.Event!.Title,
                p.Order.Event.StartsAtUtc,
                OrganizerName = p.Order.Event.Organizer.DisplayName
            })
            .OrderByDescending(g => g.Key.StartsAtUtc)
            .ThenBy(g => g.Key.EventId)
            .Select(g => new SalesReportRowDto
            {
                EventId = g.Key.EventId,
                Title = g.Key.Title,
                StartsAtUtc = g.Key.StartsAtUtc,
                OrganizerName = g.Key.OrganizerName,
                Orders = g.Count(),
                TicketsSold = g.Sum(p => p.Order.Seats.Count),
                TicketsRefunded = g.Sum(p => p.Status == PaymentStatus.Refunded ? p.Order.Seats.Count : 0),
                GrossBase = g.Sum(p => p.AmountBase),
                RefundedBase = g.Sum(p => p.Status == PaymentStatus.Refunded ? p.AmountBase : 0m),
                NetBase = g.Sum(p => p.Status == PaymentStatus.Succeeded ? p.AmountBase : 0m)
            });
    }
}