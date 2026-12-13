namespace Market.Application.Modules.Sales.Tickets.Queries.ListByOrder;

public sealed class ListOrderTicketsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListOrderTicketsQuery, List<TicketDto>>
{
    public async Task<List<TicketDto>> Handle(ListOrderTicketsQuery request, CancellationToken ct)
    {
        int userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        // Only the buyer sees the tickets of his order: somebody else's order is "not found".
        bool isOwn = await ctx.Orders
            .AsNoTracking()
            .AnyAsync(o => o.Id == request.OrderId && o.MarketUserId == userId, ct);

        if (!isOwn)
            throw new MarketNotFoundException($"Narud\u017eba (ID={request.OrderId}) nije prona\u0111ena.");

        return await ctx.Tickets
            .AsNoTracking()
            .Where(t => t.OrderId == request.OrderId)
            .OrderBy(t => t.OrderSeat.Seat.Sector.Name)
            .ThenBy(t => t.OrderSeat.Seat.RowLabel.Length)   // "2" before "10"
            .ThenBy(t => t.OrderSeat.Seat.RowLabel)
            .ThenBy(t => t.OrderSeat.Seat.Number)
            .Select(TicketProjection.ToDto)
            .ToListAsync(ct);
    }
}