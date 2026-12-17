namespace Market.Application.Modules.Sales.TicketScans;

/// <summary>An event that can be controlled at the entrance.</summary>
public sealed class ScanEventDto
{
    public required int Id { get; init; }
    public required string Title { get; init; }
    public required DateTime StartsAtUtc { get; init; }
    public required string VenueName { get; init; }
}