using Market.Application.Modules.Settings.Commands.Update;
using Market.Application.Modules.Settings.Queries.Get;
using Market.Shared.Constants;

namespace Market.API.Controllers;

/// <summary>
/// Application settings. Only the admin reads and changes them.
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.Admin)]
public class SettingsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<GetAppSettingsQueryDto> Get(CancellationToken ct)
    {
        var result = await sender.Send(new GetAppSettingsQuery(), ct);
        return result;
    }

    [HttpPut]
    public async Task Update(UpdateAppSettingsCommand command, CancellationToken ct)
    {
        await sender.Send(command, ct);
        // no return -> 204 No Content
    }
}