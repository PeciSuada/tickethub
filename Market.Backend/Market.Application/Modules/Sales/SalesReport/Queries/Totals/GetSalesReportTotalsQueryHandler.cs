using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.SalesReport.Queries.Totals;

public sealed class GetSalesReportTotalsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetSalesReportTotalsQuery, SalesReportTotalsDto>
{
    public async Task<SalesReportTotalsDto> Handle(GetSalesReportTotalsQuery request, CancellationToken ct)
    {
        var payments = await SalesReportQueries.FilteredPaymentsAsync(ctx, currentUser, request.From, request.To, request.Search, ct);

        // One GROUP BY over the whole filter: the database returns one row with the sums.
        var totals = await payments
            .GroupBy(_ => 1)
            .Select(g => new SalesReportTotalsDto
            {
                Events = g.Select(p => p.Order.EventId).Distinct().Count(),
                Orders = g.Count(),
                TicketsSold = g.Sum(p => p.Order.Seats.Count),
                TicketsRefunded = g.Sum(p => p.Status == PaymentStatus.Refunded ? p.Order.Seats.Count : 0),
                GrossBase = g.Sum(p => p.AmountBase),
                RefundedBase = g.Sum(p => p.Status == PaymentStatus.Refunded ? p.AmountBase : 0m),
                NetBase = g.Sum(p => p.Status == PaymentStatus.Succeeded ? p.AmountBase : 0m)
            })
            .FirstOrDefaultAsync(ct);

        // no payments in the filter = all zeros
        return totals ?? new SalesReportTotalsDto
        {
            Events = 0,
            Orders = 0,
            TicketsSold = 0,
            TicketsRefunded = 0,
            GrossBase = 0m,
            RefundedBase = 0m,
            NetBase = 0m
        };
    }
}