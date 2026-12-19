using System.Globalization;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Checkout.Commands.Pay;

public sealed class PayReservationCommandHandler(
    IAppDbContext ctx, IAppCurrentUser currentUser, ICurrencyConverter converter, IPaymentGateway gateway)
    : IRequestHandler<PayReservationCommand, PaymentResultDto>
{
    public async Task<PaymentResultDto> Handle(PayReservationCommand request, CancellationToken ct)
    {
        int userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        var nowUtc = DateTime.UtcNow;

        // 1) The own reservation must be active and not expired (an expired one cannot be paid).
        var reservation = await CheckoutCalculator.LoadPayableAsync(ctx, request.ReservationId, userId, nowUtc, ct);

        // 2) The price (promo code, currency, exchange rate) exactly as the preview showed it.
        var pricing = await CheckoutCalculator.CalculateAsync(
            ctx, converter, reservation, request.PromoCode, request.Currency, nowUtc, ct);

        string reference = $"ORD-{nowUtc.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";

        // The exchange rate can change while the buyer fills in the card: the amount he saw must still be the amount at the
        // current rate, otherwise nothing is charged and he sees the new amount first.
        if (request.ExpectedAmount is { } expected && expected != pricing.Amount)
        {
            throw new MarketBusinessRuleException(
                "payment.rate_changed",
                $"Kurs se promijenio. Novi iznos je {Market.Application.Common.RegionalFormat.Number(pricing.Amount)} {pricing.Currency}. Provjerite iznos i poku\u0161ajte ponovo.");
        }

        // 3) Charge the card. A declined card stops here: nothing is saved and the reservation stays active (the buyer can retry).
        var charge = await gateway.ChargeAsync(
            new PaymentGatewayCharge(pricing.Amount, pricing.Currency, reference, request.CardNumber), ct);

        if (!charge.Success || charge.TransactionId is null)
            throw new MarketBusinessRuleException("payment.declined", charge.FailureReason ?? "Pla\u0107anje nije uspjelo.");

        // 4) Everything below is saved by ONE SaveChanges = one database transaction.
        var order = new OrderEntity
        {
            ReferenceNumber = reference,
            MarketUserId = userId,
            OrderedAtUtc = nowUtc,
            PaidAtUtc = nowUtc,
            Status = OrderStatusType.Paid,
            TotalAmount = pricing.TotalBase,
            ReservationId = reservation.Id,
            EventId = reservation.EventId,
            PromoCodeId = pricing.Promo?.Id,
            PromoDiscountPercent = pricing.Promo is null ? null : pricing.DiscountPercent,
            PromoDiscountAmount = pricing.Promo is null ? null : pricing.DiscountBase,
            Currency = pricing.Currency,
            CurrencyAmount = pricing.Amount,
            ExchangeRateToBase = pricing.RateToBase,
            RateDateUtc = pricing.RateDateUtc,
            CreatedAtUtc = nowUtc,
            Seats = reservation.Seats.Select(s => new OrderSeatEntity
            {
                EventId = s.EventId,
                SeatId = s.SeatId,
                Price = s.Price,
                IsActive = true,
                CreatedAtUtc = nowUtc
            }).ToList(),
            Payments =
            [
                new PaymentEntity
                {
                    Status = PaymentStatus.Succeeded,
                    Currency = pricing.Currency,
                    Amount = pricing.Amount,
                    AmountBase = pricing.TotalBase,
                    ExchangeRateToBase = pricing.RateToBase,
                    RateDateUtc = pricing.RateDateUtc,
                    ProviderReference = charge.TransactionId,
                    CardLast4 = LastFourDigits(request.CardNumber),
                    PaidAtUtc = nowUtc,
                    CreatedAtUtc = nowUtc
                }
            ]
        };

        ctx.Orders.Add(order);

        // one ticket per sold seat, with a random code (saved together with the order, so a paid order always has its tickets)
        foreach (var orderSeat in order.Seats)
        {
            order.Tickets.Add(new TicketEntity
            {
                OrderSeat = orderSeat,
                Code = TicketEntity.NewCode(),
                Status = TicketStatus.Valid,
                CreatedAtUtc = nowUtc
            });
        }

        // the reservation is finished; its seats are now held by the order (unique index of OrderSeats)
        reservation.Status = ReservationStatus.Completed;
        foreach (var seat in reservation.Seats)
            seat.IsActive = false;

        // one more use of the promo code (UsedCount is a concurrency token, see PromoCodeConfiguration)
        if (pricing.Promo is not null)
            pricing.Promo.UsedCount++;

        try
        {
            await ctx.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // The money was charged but the order could not be saved (a seat was sold in the meantime, or the
            // last use of the promo code was taken): give the money back and tell the buyer.
            await gateway.RefundAsync(charge.TransactionId, pricing.Amount, pricing.Currency, CancellationToken.None);

            throw new MarketConflictException(
                "Pla\u0107anje nije moglo biti zavr\u0161eno (sjedi\u0161te je u me\u0111uvremenu prodano ili je promo kod iskori\u0161ten). Novac je vra\u0107en.");
        }

        return new PaymentResultDto
        {
            OrderId = order.Id,
            ReferenceNumber = order.ReferenceNumber,
            Currency = pricing.Currency,
            Amount = pricing.Amount,
            TotalBase = pricing.TotalBase,
            RateToBase = pricing.RateToBase,
            PaidAtUtc = nowUtc
        };
    }

    private static string? LastFourDigits(string cardNumber)
    {
        var digits = new string(cardNumber.Where(char.IsDigit).ToArray());
        return digits.Length >= 4 ? digits[^4..] : null;
    }
}