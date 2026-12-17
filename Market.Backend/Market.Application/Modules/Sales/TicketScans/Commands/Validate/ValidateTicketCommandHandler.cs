using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.TicketScans.Commands.Validate;

public sealed class ValidateTicketCommandHandler(IAppDbContext ctx)
    : IRequestHandler<ValidateTicketCommand, ValidateTicketResultDto>
{
    public async Task<ValidateTicketResultDto> Handle(ValidateTicketCommand request, CancellationToken ct)
    {
        var code = request.Code.Trim().ToLowerInvariant();
        var nowUtc = DateTime.UtcNow;

        // 1) Read the ticket, only to find out WHY it is rejected (this read decides nothing about "used").
        var ticket = await ctx.Tickets
            .AsNoTracking()
            .Where(t => t.Code == code)
            .Select(t => new TicketInfo(
                t.Status,
                t.UsedAtUtc,
                t.OrderSeat.EventId,
                t.OrderSeat.Event.Title,
                t.OrderSeat.Seat.Sector.Name,
                t.OrderSeat.Seat.RowLabel,
                t.OrderSeat.Seat.Number))
            .FirstOrDefaultAsync(ct);

        if (ticket is null)
            return Result(TicketScanOutcome.Unknown, "Nepoznata karta.");

        if (ticket.Status == TicketStatus.Cancelled)
            return Result(TicketScanOutcome.Cancelled, "Karta je otkazana.", ticket);

        // A ticket of another event is rejected BEFORE the update, so it stays valid for its own event.
        if (ticket.EventId != request.EventId)
            return Result(TicketScanOutcome.WrongEvent, "Karta je za drugi doga\u0111aj.", ticket);

        if (ticket.Status == TicketStatus.Used)
            return Result(TicketScanOutcome.AlreadyUsed, "Karta je ve\u0107 iskori\u0161tena.", ticket);

        // 2) ONE conditional UPDATE: the database changes the row only if it is still valid and not used.
        // If two scanners scan the same ticket at the same moment, the database lets only one UPDATE through.
        var changed = await ctx.Tickets
            .Where(t => t.Code == code && t.Status == TicketStatus.Valid && t.UsedAtUtc == null)
            .ExecuteUpdateAsync(s => s
                .SetProperty(t => t.Status, TicketStatus.Used)
                .SetProperty(t => t.UsedAtUtc, nowUtc)
                .SetProperty(t => t.ModifiedAtUtc, nowUtc), ct);

        // 3) The number of changed rows decides: 1 = this scan used the ticket, 0 = somebody was faster (or it was cancelled).
        if (changed == 1)
            return Result(TicketScanOutcome.Accepted, "Karta je va\u017ee\u0107a. Ulaz dozvoljen.", ticket, nowUtc);

        var after = await ctx.Tickets
            .AsNoTracking()
            .Where(t => t.Code == code)
            .Select(t => new { t.Status, t.UsedAtUtc })
            .FirstAsync(ct);

        return after.Status == TicketStatus.Cancelled
            ? Result(TicketScanOutcome.Cancelled, "Karta je otkazana.", ticket)
            : Result(TicketScanOutcome.AlreadyUsed, "Karta je ve\u0107 iskori\u0161tena.", ticket, after.UsedAtUtc);
    }

    private static ValidateTicketResultDto Result(TicketScanOutcome outcome, string message) => new()
    {
        Outcome = outcome,
        Message = message
    };

    private sealed record TicketInfo(
        TicketStatus Status,
        DateTime? UsedAtUtc,
        int EventId,
        string EventTitle,
        string SectorName,
        string RowLabel,
        int Number);

    private static ValidateTicketResultDto Result(TicketScanOutcome outcome, string message, TicketInfo ticket, DateTime? usedAtUtc = null) => new()
    {
        Outcome = outcome,
        Message = message,
        EventTitle = ticket.EventTitle,
        SectorName = ticket.SectorName,
        RowLabel = ticket.RowLabel,
        Number = ticket.Number,
        UsedAtUtc = usedAtUtc ?? ticket.UsedAtUtc
    };
}