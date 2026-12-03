namespace Market.Application.Modules.Catalog.Events.Queries.Lookups;

public sealed class GetEventLookupsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetEventLookupsQuery, GetEventLookupsQueryDto>
{
    public async Task<GetEventLookupsQueryDto> Handle(GetEventLookupsQuery request, CancellationToken ct)
    {
        var categories = await ctx.EventCategories
            .AsNoTracking()
            .Where(x => x.IsEnabled)
            .OrderBy(x => x.Name)
            .Select(x => new EventLookupItemDto { Id = x.Id, Name = x.Name })
            .ToListAsync(ct);

        var venues = await ctx.Venues
            .AsNoTracking()
            .Where(x => x.IsEnabled)
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Select(x => new EventVenueLookupItemDto { Id = x.Id, Name = x.Name, CityName = x.City.Name })
            .ToListAsync(ct);

        return new GetEventLookupsQueryDto { Categories = categories, Venues = venues };
    }
}