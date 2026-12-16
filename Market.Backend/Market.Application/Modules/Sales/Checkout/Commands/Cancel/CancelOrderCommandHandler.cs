using Market.Application.Modules.Settings;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Checkout.Commands.Cancel;

public sealed class CancelOrderCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser, IPaymentGateway gateway)
    : IRequestHandler<CancelOrderCommand, RefundResultDto>
{
    public async Task<RefundResultDto> Handle(CancelOrderCommand request, CancellationToken ct)
    {
        int userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        var nowUtc = DateTime.UtcNow;

        // Only the buyer can cancel his own order: somebody else's order is "not found".
        var order = await ctx.Orders
            .Include(o => o.Seats)
            .Include(o => o.Tickets)
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId && o.MarketUserId == userId, ct)
            ?? throw new MarketNotFoundException($"Narud\u017eba (ID={request.OrderId}) nije prona\u0111ena.");

        // Only a paid ticket order can be cancelled (a second click on "cancel" finds it already cancelled).
        if (order.EventId is null || order.Status != OrderStatusType.Paid)
            throw new MarketConflictException("Narud\u017eba se ne mo\u017ee otkazati (nije pla\u0107ena ili je ve\u0107 otkazana).");

        var payment = order.Payments.FirstOrDefault(p => p.Status == PaymentStatus.Succeeded)
            ?? throw new MarketConflictException("Narud\u017eba nema uspje\u0161no pla\u0107anje za povrat.");

        if (order.Tickets.Any(t => t.Status == TicketStatus.Used))
            throw new MarketBusinessRuleException("refund.ticket_used", "Karta je ve\u0107 iskori\u0161tena, otkazivanje nije mogu\u0107e.");

        // The deadline: N days before the start of the event (setting Refund.DeadlineDays).
        var startsAtUtc = await ctx.Events
            .AsNoTracking()
            .Where(e => e.Id == order.EventId)
            .Select(e => e.StartsAtUtc)
            .FirstAsync(ct);

        var settings = await AppSettingsReader.GetAsync(ctx, ct);

        if (!RefundRules.IsWithinDeadline(startsAtUtc, nowUtc, settings.RefundDeadlineDays))
        {
            throw new MarketBusinessRuleException(
                "refund.deadline",
                $"Rok za otkazivanje je pro\u0161ao (mogu\u0107e je najkasnije {settings.RefundDeadlineDays} dana prije po\u010detka doga\u0111aja).");
        }

        // What is given back comes from the payment: the SAVED currency, amount and rate (no new conversion).
        var refund = RefundRules.GetRefund(payment);

        // The money goes back first: if the provider fails, nothing is changed in our database.
        await gateway.RefundAsync(payment.ProviderReference, refund.Amount, refund.Currency, ct);

        // Everything below is saved by ONE SaveChanges = one database transaction.
        payment.Status = PaymentStatus.Refunded;
        payment.RefundedAtUtc = nowUtc;
        payment.RefundedAmount = refund.Amount;
        payment.ModifiedAtUtc = nowUtc;

        order.Status = OrderStatusType.Cancelled;
        order.ModifiedAtUtc = nowUtc;

        // the seats are free again (the unique index of OrderSeats only looks at the active ones)
        foreach (var seat in order.Seats)
        {
            seat.IsActive = false;
            seat.ModifiedAtUtc = nowUtc;
        }

        // the tickets do not work any more
        foreach (var ticket in order.Tickets)
        {
            ticket.Status = TicketStatus.Cancelled;
            ticket.ModifiedAtUtc = nowUtc;
        }

        await ctx.SaveChangesAsync(ct);

        return new RefundResultDto
        {
            OrderId = order.Id,
            ReferenceNumber = order.ReferenceNumber,
            Currency = refund.Currency,
            RefundedAmount = refund.Amount,
            RefundedBase = refund.AmountBase,
            RateToBase = refund.RateToBase,
            RefundedAtUtc = nowUtc
        };
    }
}