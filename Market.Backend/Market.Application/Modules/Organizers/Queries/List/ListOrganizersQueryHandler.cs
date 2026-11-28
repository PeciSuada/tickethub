namespace Market.Application.Modules.Organizers.Queries.List;

public sealed class ListOrganizersQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListOrganizersQuery, PageResult<ListOrganizersQueryDto>>
{
    public async Task<PageResult<ListOrganizersQueryDto>> Handle(
        ListOrganizersQuery request, CancellationToken ct)
    {
        var q = ctx.Organizers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            q = q.Where(x => x.DisplayName.Contains(search) || x.User.Email.Contains(search));
        }

        // ThenBy(Id) keeps the order stable, so paging never skips or repeats rows.
        var projectedQuery = q
            .OrderBy(x => x.DisplayName)
            .ThenBy(x => x.Id)
            .Select(x => new ListOrganizersQueryDto
            {
                Id = x.Id,
                UserId = x.UserId,
                DisplayName = x.DisplayName,
                UserFullName = x.User.Firstname + " " + x.User.Lastname,
                UserEmail = x.User.Email,
                ContactEmail = x.ContactEmail,
                PhoneNumber = x.PhoneNumber,
                WebsiteUrl = x.WebsiteUrl
            });

        return await PageResult<ListOrganizersQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}