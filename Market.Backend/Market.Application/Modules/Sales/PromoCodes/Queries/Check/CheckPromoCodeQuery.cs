namespace Market.Application.Modules.Sales.PromoCodes.Queries.Check;

/// <summary>
/// Can the logged-in buyer use this code for this event now? (The same rules the order uses.)
/// </summary>
public sealed class CheckPromoCodeQuery : IRequest<CheckPromoCodeDto>
{
    public string Code { get; set; } = string.Empty;
    public int EventId { get; set; }
}

public sealed class CheckPromoCodeDto
{
    public required string Code { get; init; }
    public required int DiscountPercent { get; init; }
}