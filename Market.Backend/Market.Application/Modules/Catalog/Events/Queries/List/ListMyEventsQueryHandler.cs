namespace Market.Application.Modules.Catalog.Events.Queries.List;

public sealed class ListMyEventsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListMyEventsQuery, PageResult<EventListItemDto>>
{
    public async Task<PageResult<EventListItemDto>> Handle(ListMyEventsQuery request, CancellationToken ct)
    {
        int organizerId = await EventOwnership.GetOrganizerIdAsync(ctx, currentUser, ct);

        // The owner filter comes first and is always applied.
        var q = ctx.Events.AsNoTracking().Where(x => x.OrganizerId == organizerId);
        q = EventListHelper.ApplyFilters(q, request.Search, request.Status, request.EventCategoryId);

        return await PageResult<EventListItemDto>.FromQueryableAsync(EventListHelper.Project(q), request.Paging, ct);
    }
}