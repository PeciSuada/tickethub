namespace Market.Application.Modules.Sales.SalesReport.Queries.List;

public sealed class ListSalesReportQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListSalesReportQuery, PageResult<SalesReportRowDto>>
{
    public async Task<PageResult<SalesReportRowDto>> Handle(ListSalesReportQuery request, CancellationToken ct)
    {
        var payments = await SalesReportQueries.FilteredPaymentsAsync(ctx, currentUser, request.From, request.To, request.Search, ct);

        return await PageResult<SalesReportRowDto>.FromQueryableAsync(SalesReportQueries.GroupByEvent(payments), request.Paging, ct);
    }
}