namespace Market.Application.Modules.Organizers.Queries.List;

public sealed class ListOrganizersQueryDto
{
    public required int Id { get; init; }
    public required int UserId { get; init; }
    public required string DisplayName { get; init; }
    public required string UserFullName { get; init; }
    public required string UserEmail { get; init; }
    public string? ContactEmail { get; init; }
    public string? PhoneNumber { get; init; }
    public string? WebsiteUrl { get; init; }
}