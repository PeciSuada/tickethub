using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders.Queries.GetById;

public sealed class GetOrderByIdQueryDto
{
    public required int Id { get; init; }
    public required string ReferenceNumber { get; init; }
    public required GetByIdOrderQueryDtoUser User { get; init; }
    public required DateTime OrderedAtUtc { get; set; }
    public required DateTime? PaidAtUtc { get; set; }
    public required OrderStatusType Status { get; set; }
    public required decimal TotalAmount { get; set; }
    public required string? Note { get; set; }
    public required List<GetByIdOrderQueryDtoItem> Items { get; set; }

    /// <summary>Ticket orders: the event, the sold seats and what was paid. Empty/null for product orders.</summary>
    public string? EventTitle { get; set; }
    public decimal? RefundedAmount { get; set; }
    public DateTime? RefundedAtUtc { get; set; }
    public string? Currency { get; set; }
    public decimal? CurrencyAmount { get; set; }
    public decimal? ExchangeRateToBase { get; set; }
    public int? PromoDiscountPercent { get; set; }
    public decimal? PromoDiscountAmount { get; set; }
    public List<GetByIdOrderQueryDtoSeat> Seats { get; set; } = [];

}
public sealed class GetByIdOrderQueryDtoUser
{
    public required string UserFirstname { get; set; }
    public required string UserLastname { get; set; }
    public required string? UserAddress { get; set; }
    public required string? UserCity { get; set; }
}

public class GetByIdOrderQueryDtoItem
{
    public required int Id { get; set; }
    public required GetByIdOrderQueryDtoItemProduct Product { get; set; }
    public required decimal Quantity { get; set; }
    public required decimal UnitPrice { get; set; }
    public required decimal Subtotal { get; set; }
    public required decimal? DiscountAmount { get; set; }
    public required decimal? DiscountPercent { get; set; }
    public required decimal Total { get; set; }

}

public class GetByIdOrderQueryDtoSeat
{
    public required int Id { get; set; }
    public required string SectorName { get; set; }
    public required string RowLabel { get; set; }
    public required int Number { get; set; }
    public required decimal Price { get; set; }
}

public class GetByIdOrderQueryDtoItemProduct
{
    public required int ProductId { get; set; }
    public required string ProductName { get; set; }
    public required string ProductCategoryName { get; set; }

}