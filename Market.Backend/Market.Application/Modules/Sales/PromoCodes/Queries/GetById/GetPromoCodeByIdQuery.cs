namespace Market.Application.Modules.Sales.PromoCodes.Queries.GetById;

public sealed class GetPromoCodeByIdQuery : IRequest<PromoCodeDto>
{
    public int Id { get; set; }
}