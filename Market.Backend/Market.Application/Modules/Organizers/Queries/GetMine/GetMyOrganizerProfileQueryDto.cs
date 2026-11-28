namespace Market.Application.Modules.Organizers.Queries.GetMine;

public sealed class GetMyOrganizerProfileQueryDto
{
    public required int Id { get; init; }
    public required string DisplayName { get; init; }
    public string? Description { get; init; }
    public string? ContactEmail { get; init; }
    public string? PhoneNumber { get; init; }
    public string? WebsiteUrl { get; init; }
    public required string UserEmail { get; init; }
}