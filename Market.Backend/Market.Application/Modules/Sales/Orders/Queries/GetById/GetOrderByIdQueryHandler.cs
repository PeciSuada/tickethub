namespace Market.Application.Modules.Sales.Orders.Queries.GetById;

public sealed class GetOrderByIdQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
        : IRequestHandler<GetOrderByIdQuery, GetOrderByIdQueryDto>
{

    public async Task<GetOrderByIdQueryDto> Handle(GetOrderByIdQuery request, CancellationToken ct)
    {
        var q = ctx.Orders
            .Where(c => c.Id == request.Id);

        if (!currentUser.IsAdmin)
        {
            q = q.Where(x => x.MarketUserId == currentUser.UserId);
        }

        var dto = await q
            .Select(x => new GetOrderByIdQueryDto
            {
                Id = x.Id,
                ReferenceNumber = x.ReferenceNumber,
                User = new GetByIdOrderQueryDtoUser
                {
                    UserFirstname = x.MarketUser!.Firstname,
                    UserLastname = x.MarketUser!.Lastname,
                    UserAddress = x.MarketUser!.Address,
                    UserCity = x.MarketUser!.City,
                },
                OrderedAtUtc = x.OrderedAtUtc,
                PaidAtUtc = x.PaidAtUtc,
                Status = x.Status,
                TotalAmount = x.TotalAmount,
                Note = x.Note,
                EventTitle = x.Event != null ? x.Event.Title : null,
                RefundedAmount = x.Payments
                    .Where(p => p.Status == Market.Domain.Entities.Sales.PaymentStatus.Refunded)
                    .Select(p => p.RefundedAmount)
                    .FirstOrDefault(),
                RefundedAtUtc = x.Payments
                    .Where(p => p.Status == Market.Domain.Entities.Sales.PaymentStatus.Refunded)
                    .Select(p => p.RefundedAtUtc)
                    .FirstOrDefault(),
                Currency = x.Currency,
                CurrencyAmount = x.CurrencyAmount,
                ExchangeRateToBase = x.ExchangeRateToBase,
                PromoDiscountPercent = x.PromoDiscountPercent,
                PromoDiscountAmount = x.PromoDiscountAmount,
                Seats = x.Seats
                    .OrderBy(s => s.Seat.Sector.Name)
                    .ThenBy(s => s.Seat.RowLabel.Length)
                    .ThenBy(s => s.Seat.RowLabel)
                    .ThenBy(s => s.Seat.Number)
                    .Select(s => new GetByIdOrderQueryDtoSeat
                    {
                        Id = s.Id,
                        SectorName = s.Seat.Sector.Name,
                        RowLabel = s.Seat.RowLabel,
                        Number = s.Seat.Number,
                        Price = s.Price
                    })
                    .ToList(),
                //"x.Items" ili "ctx.OrderItems.Where(x => x.OrderId == x.Id)"
                Items = x.Items.Select(i => new GetByIdOrderQueryDtoItem
                {
                    Id = i.Id,
                    Product = new GetByIdOrderQueryDtoItemProduct
                    {
                        ProductId = i.ProductId,
                        ProductName = i.Product!.Name,
                        ProductCategoryName = i.Product!.Category!.Name
                    },
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    Subtotal = i.Subtotal,
                    DiscountAmount = i.DiscountAmount,
                    DiscountPercent = i.DiscountPercent,
                    Total = i.Total
                }).ToList()
            }).FirstOrDefaultAsync(ct);

        if (dto == null)
        {
            throw new MarketNotFoundException($"Narudžba (ID={request.Id}) nije pronađena.");
        }

        return dto;
    }
}
