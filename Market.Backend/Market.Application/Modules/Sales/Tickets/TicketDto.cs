using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Tickets;

/// <summary>
/// A ticket with everything the buyer needs to show it: the code (for the QR), the event and the seat.
/// </summary>
public sealed class TicketDto
{
    public required int Id { get; init; }
    public required int OrderId { get; init; }
    public required string OrderReference { get; init; }

    /// <summary>The random code. The QR code contains only this value.</summary>
    public required string Code { get; init; }
    public required TicketStatus Status { get; init; }
    public required DateTime? UsedAtUtc { get; init; }

    public required int EventId { get; init; }
    public required string EventTitle { get; init; }
    public required DateTime EventStartsAtUtc { get; init; }

    public required string SectorName { get; init; }
    public required string RowLabel { get; init; }
    public required int Number { get; init; }
}