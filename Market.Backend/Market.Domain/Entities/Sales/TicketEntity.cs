using Market.Domain.Common;

namespace Market.Domain.Entities.Sales;

/// <summary>
/// A ticket: the proof that one seat of an event was bought. There is one ticket per sold seat (order seat).
/// The QR code on the ticket contains ONLY <see cref="Code" />, nothing else: the server finds everything else by the code.
/// </summary>
public class TicketEntity : BaseEntity
{
    public int OrderId { get; set; }
    public OrderEntity Order { get; set; } = null!;

    /// <summary>
    /// The sold seat (it knows the event and the seat) this ticket belongs to.
    /// </summary>
    public int OrderSeatId { get; set; }
    public OrderSeatEntity OrderSeat { get; set; } = null!;

    /// <summary>
    /// Random code (GUID without dashes, 32 characters). It cannot be guessed and is unique (unique index).
    /// </summary>
    public string Code { get; set; } = string.Empty;

    public TicketStatus Status { get; set; } = TicketStatus.Valid;

    /// <summary>
    /// When the ticket was scanned at the entrance (UTC). (optional)
    /// </summary>
    public DateTime? UsedAtUtc { get; set; }

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int CodeLength = 32;
    }

    /// <summary>
    /// A new random ticket code. Guid.NewGuid() uses the random generator of the operating system.
    /// </summary>
    public static string NewCode() => Guid.NewGuid().ToString("N");
}