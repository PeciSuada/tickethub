namespace Market.Application.Modules.Sales.TicketScans;

/// <summary>
/// The answer of the entrance control. Only Accepted lets the person in.
/// </summary>
public enum TicketScanOutcome
{
    /// <summary>The ticket was valid and is now marked as used.</summary>
    Accepted = 1,

    /// <summary>There is no ticket with this code.</summary>
    Unknown = 2,

    /// <summary>The ticket was already scanned (see UsedAtUtc).</summary>
    AlreadyUsed = 3,

    /// <summary>The ticket was cancelled (the order was refunded).</summary>
    Cancelled = 4,

    /// <summary>The ticket is real, but for another event. It is NOT marked as used.</summary>
    WrongEvent = 5
}