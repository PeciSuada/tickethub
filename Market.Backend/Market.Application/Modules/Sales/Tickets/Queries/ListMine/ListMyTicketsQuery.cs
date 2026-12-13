using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Tickets.Queries.ListMine;

public sealed class ListMyTicketsQuery : BasePagedQuery<TicketDto>
{
    /// <summary>Search by event title (contains, case-insensitive). (optional)</summary>
    public string? Search { get; init; }

    /// <summary>Only tickets with this status. (optional)</summary>
    public TicketStatus? Status { get; init; }
}