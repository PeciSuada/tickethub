namespace Market.Application.Modules.Sales.Tickets.Queries.ListByOrder;

public sealed class ListOrderTicketsQuery : IRequest<List<TicketDto>>
{
    public int OrderId { get; set; }
}