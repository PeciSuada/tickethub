namespace Market.Application.Modules.Sales.Checkout.Commands.Cancel;

public sealed class CancelOrderCommand : IRequest<RefundResultDto>
{
    public int OrderId { get; set; }
}