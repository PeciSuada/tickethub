namespace Market.Application.Modules.Sales.PromoCodes.Commands.Delete;

public sealed class DeletePromoCodeCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}