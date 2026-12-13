namespace Market.Application.Modules.Sales.PromoCodes;

/// <summary>
/// A promo code as the admin or the organizer sees it (list and details).
/// </summary>
public sealed class PromoCodeDto
{
    public required int Id { get; init; }
    public required string Code { get; init; }
    public required int DiscountPercent { get; init; }
    public required DateTime? ValidFromUtc { get; init; }
    public required DateTime? ValidToUtc { get; init; }
    public required int? MaxUses { get; init; }
    public required int UsedCount { get; init; }
    public required bool IsActive { get; init; }
    public required int? EventId { get; init; }
    public required string? EventTitle { get; init; }
}