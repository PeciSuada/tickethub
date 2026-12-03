namespace Market.Application.Modules.Catalog.EventPrices.Commands.Remove;

public sealed class RemoveEventPriceCommand : IRequest<Unit>
{
    public required int EventId { get; set; }
    public required int SeatCategoryId { get; set; }
}