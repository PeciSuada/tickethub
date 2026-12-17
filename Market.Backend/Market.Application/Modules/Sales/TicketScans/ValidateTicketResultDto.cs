namespace Market.Application.Modules.Sales.TicketScans;

public sealed class ValidateTicketResultDto
{
    public required TicketScanOutcome Outcome { get; init; }

    /// <summary>Short text for the scanner screen.</summary>
    public required string Message { get; init; }

    // Details of the ticket (empty when the code is unknown)
    public string? EventTitle { get; init; }
    public string? SectorName { get; init; }
    public string? RowLabel { get; init; }
    public int? Number { get; init; }

    /// <summary>When the ticket was scanned (set for Accepted and AlreadyUsed).</summary>
    public DateTime? UsedAtUtc { get; init; }
}