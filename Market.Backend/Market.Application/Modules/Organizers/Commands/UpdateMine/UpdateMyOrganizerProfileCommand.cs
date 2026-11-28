namespace Market.Application.Modules.Organizers.Commands.UpdateMine;

/// <summary>
/// Updates the own profile of the logged-in organizer. There is no id: only the own profile can be changed.
/// </summary>
public sealed class UpdateMyOrganizerProfileCommand : IRequest<Unit>
{
    public required string DisplayName { get; set; }
    public string? Description { get; set; }
    public string? ContactEmail { get; set; }
    public string? PhoneNumber { get; set; }
    public string? WebsiteUrl { get; set; }
}