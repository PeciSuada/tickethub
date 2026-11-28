namespace Market.Application.Modules.Organizers.Queries.List;

public sealed class ListOrganizersQuery : BasePagedQuery<ListOrganizersQueryDto>
{
    /// <summary>
    /// Searches the display name and the e-mail of the user account.
    /// </summary>
    public string? Search { get; init; }
}