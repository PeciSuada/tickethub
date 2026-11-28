using Market.Application.Modules.Organizers.Commands.UpdateMine;
using Market.Application.Modules.Organizers.Queries.GetMine;
using Market.Application.Modules.Organizers.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class OrganizersController(ISender sender) : ControllerBase
{
    // Admin: all organizers (paging and search).
    [HttpGet]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<PageResult<ListOrganizersQueryDto>> List([FromQuery] ListOrganizersQuery query, CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        return result;
    }

    // Organizer: own profile. There is no id in the route, the user comes from the token.
    [HttpGet("me")]
    [Authorize(Policy = PolicyNames.Organizer)]
    public async Task<GetMyOrganizerProfileQueryDto> GetMine(CancellationToken ct)
    {
        var profile = await sender.Send(new GetMyOrganizerProfileQuery(), ct);
        return profile;
    }

    [HttpPut("me")]
    [Authorize(Policy = PolicyNames.Organizer)]
    public async Task UpdateMine(UpdateMyOrganizerProfileCommand command, CancellationToken ct)
    {
        await sender.Send(command, ct);
        // no return -> 204 No Content
    }
}