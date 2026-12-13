namespace Market.Application.Modules.Sales.PromoCodes.Commands.Update;

public sealed class UpdatePromoCodeCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public int DiscountPercent { get; set; }
    public DateTime? ValidFromUtc { get; set; }
    public DateTime? ValidToUtc { get; set; }
    public int? MaxUses { get; set; }
    public bool IsActive { get; set; } = true;
    public int? EventId { get; set; }
}