using System.Linq.Expressions;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Tickets;

/// <summary>
/// One place that turns a ticket row into <see cref="TicketDto" /> (used by "tickets of an order" and "my tickets").
/// An Expression is translated to SQL, so only the needed columns are read.
/// </summary>
internal static class TicketProjection
{
    public static readonly Expression<Func<TicketEntity, TicketDto>> ToDto = t => new TicketDto
    {
        Id = t.Id,
        OrderId = t.OrderId,
        OrderReference = t.Order.ReferenceNumber,
        Code = t.Code,
        Status = t.Status,
        UsedAtUtc = t.UsedAtUtc,
        EventId = t.OrderSeat.EventId,
        EventTitle = t.OrderSeat.Event.Title,
        EventStartsAtUtc = t.OrderSeat.Event.StartsAtUtc,
        SectorName = t.OrderSeat.Seat.Sector.Name,
        RowLabel = t.OrderSeat.Seat.RowLabel,
        Number = t.OrderSeat.Seat.Number
    };
}