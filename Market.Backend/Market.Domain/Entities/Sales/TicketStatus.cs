namespace Market.Domain.Entities.Sales;

/// <summary>
/// State of a ticket.
/// </summary>
public enum TicketStatus
{
    /// <summary>The ticket can be used at the entrance.</summary>
    Valid = 1,

    /// <summary>The ticket was already scanned at the entrance.</summary>
    Used = 2,

    /// <summary>The ticket was cancelled (refund), it does not work any more.</summary>
    Cancelled = 3
}