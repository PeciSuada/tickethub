namespace Market.Application.Modules.Catalog.Events.Commands.Image.Delete;

public sealed class DeleteEventImageCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}