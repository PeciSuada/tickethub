namespace Market.Application.Modules.Catalog.Events.Queries.GetPublicDetails;

/// <summary>
/// Details of one event for buyers (no login needed): data of the event and the seat map with prices.
/// </summary>
public sealed class GetPublicEventDetailsQuery : IRequest<GetPublicEventDetailsQueryDto>
{
    public required int Id { get; init; }
}