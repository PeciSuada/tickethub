namespace Market.Application.Modules.Catalog.Events.Queries.GetMyById;

public sealed class GetMyEventByIdQuery : IRequest<GetMyEventByIdQueryDto>
{
    public required int Id { get; set; }
}