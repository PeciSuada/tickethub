namespace Market.Application.Modules.Sales.PromoCodes.Queries.List;

public sealed class ListPromoCodesQuery : BasePagedQuery<PromoCodeDto>
{
    /// <summary>Search by code (contains, case-insensitive). (optional)</summary>
    public string? Search { get; init; }

    /// <summary>Only active (true) or only inactive (false) codes. (optional)</summary>
    public bool? IsActive { get; init; }
}