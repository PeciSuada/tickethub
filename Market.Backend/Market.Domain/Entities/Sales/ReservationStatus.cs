namespace Market.Domain.Entities.Sales;

/// <summary>
/// Life of a reservation. Only an Active reservation holds seats.
/// </summary>
public enum ReservationStatus
{
    /// <summary>The seats are held until ExpiresAtUtc.</summary>
    Active = 0,

    /// <summary>The buyer cancelled it, the seats are free again.</summary>
    Cancelled = 1,

    /// <summary>The time ran out, the seats are free again.</summary>
    Expired = 2,

    /// <summary>The buyer paid (the order flow sets this).</summary>
    Completed = 3
}