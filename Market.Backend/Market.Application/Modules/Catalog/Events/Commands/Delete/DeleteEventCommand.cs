namespace Market.Application.Modules.Catalog.Events.Commands.Delete;

public sealed class DeleteEventCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}