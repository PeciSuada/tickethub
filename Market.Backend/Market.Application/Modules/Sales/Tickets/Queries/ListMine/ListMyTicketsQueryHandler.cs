namespace Market.Application.Modules.Sales.Tickets.Queries.ListMine;

public sealed class ListMyTicketsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListMyTicketsQuery, PageResult<TicketDto>>
{
    public async Task<PageResult<TicketDto>> Handle(ListMyTicketsQuery request, CancellationToken ct)
    {
        int userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        // The owner filter comes first and is always applied: a buyer never sees tickets of other buyers.
        var q = ctx.Tickets
            .AsNoTracking()
            .Where(t => t.Order.MarketUserId == userId);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            q = q.Where(t => t.OrderSeat.Event.Title.Contains(term));
        }

        if (request.Status is not null)
            q = q.Where(t => t.Status == request.Status);

        // Newest first; Id makes the order stable for paging.
        var projectedQuery = q
            .OrderByDescending(t => t.Id)
            .Select(TicketProjection.ToDto);

        return await PageResult<TicketDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}