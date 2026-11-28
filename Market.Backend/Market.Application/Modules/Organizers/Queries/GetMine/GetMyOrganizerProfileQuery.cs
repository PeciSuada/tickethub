namespace Market.Application.Modules.Organizers.Queries.GetMine;

/// <summary>
/// Own profile of the logged-in organizer. There is no id: the user comes from the access token.
/// </summary>
public sealed class GetMyOrganizerProfileQuery : IRequest<GetMyOrganizerProfileQueryDto>
{
}