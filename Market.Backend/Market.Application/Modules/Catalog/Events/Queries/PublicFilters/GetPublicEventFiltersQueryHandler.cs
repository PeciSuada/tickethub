using Market.Application.Modules.Catalog.Events.Queries.Lookups;

namespace Market.Application.Modules.Catalog.Events.Queries.PublicFilters;

public sealed class GetPublicEventFiltersQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetPublicEventFiltersQuery, GetPublicEventFiltersQueryDto>
{
    public async Task<GetPublicEventFiltersQueryDto> Handle(GetPublicEventFiltersQuery request, CancellationToken ct)
    {
        var categories = await ctx.EventCategories
            .AsNoTracking()
            .Where(x => x.IsEnabled)
            .OrderBy(x => x.Name)
            .Select(x => new EventLookupItemDto { Id = x.Id, Name = x.Name })
            .ToListAsync(ct);

        var cities = await ctx.Cities
            .AsNoTracking()
            .Where(x => x.IsEnabled)
            .OrderBy(x => x.Name)
            .Select(x => new EventLookupItemDto { Id = x.Id, Name = x.Name })
            .ToListAsync(ct);

        return new GetPublicEventFiltersQueryDto { Categories = categories, Cities = cities };
    }
}