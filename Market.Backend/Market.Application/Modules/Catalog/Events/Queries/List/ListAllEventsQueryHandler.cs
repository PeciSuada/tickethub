namespace Market.Application.Modules.Catalog.Events.Queries.List;

public sealed class ListAllEventsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListAllEventsQuery, PageResult<EventListItemDto>>
{
    public async Task<PageResult<EventListItemDto>> Handle(ListAllEventsQuery request, CancellationToken ct)
    {
        var q = EventListHelper.ApplyFilters(ctx.Events.AsNoTracking(), request.Search, request.Status, request.EventCategoryId);

        return await PageResult<EventListItemDto>.FromQueryableAsync(EventListHelper.Project(q), request.Paging, ct);
    }
}