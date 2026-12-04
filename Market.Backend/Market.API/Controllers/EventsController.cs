using Market.Application.Modules.Catalog.Events.Commands.Create;
using Market.Application.Modules.Catalog.Events.Commands.Delete;
using Market.Application.Modules.Catalog.Events.Commands.Image.Delete;
using Market.Application.Modules.Catalog.Events.Commands.Image.Upload;
using Market.Application.Modules.Catalog.Events.Commands.Update;
using Market.Application.Modules.Catalog.Events.Queries.GetMyById;
using Market.Application.Modules.Catalog.Events.Queries.GetPublicDetails;
using Market.Application.Modules.Catalog.Events.Queries.List;
using Market.Application.Modules.Catalog.Events.Queries.ListPublic;
using Market.Application.Modules.Catalog.Events.Queries.Lookups;
using Market.Application.Modules.Catalog.Events.Queries.PublicFilters;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class EventsController(ISender sender) : ControllerBase
{
    // Public (no login): published upcoming events with search, filters and paging.
    [HttpGet]
    [AllowAnonymous]
    public async Task<PageResult<PublicEventListItemDto>> ListPublic([FromQuery] ListPublicEventsQuery query, CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        return result;
    }

    // Public (no login): enabled categories and cities for the filters of the public list.
    [HttpGet("filters")]
    [AllowAnonymous]
    public async Task<GetPublicEventFiltersQueryDto> PublicFilters(CancellationToken ct)
    {
        var result = await sender.Send(new GetPublicEventFiltersQuery(), ct);
        return result;
    }

    // Organizer: dropdown data for the event form (enabled categories and venues).
    [HttpGet("lookups")]
    [Authorize(Policy = PolicyNames.Organizer)]
    public async Task<GetEventLookupsQueryDto> Lookups(CancellationToken ct)
    {
        var result = await sender.Send(new GetEventLookupsQuery(), ct);
        return result;
    }

    // Organizer: own events only (the organizer comes from the token, not from the request).
    [HttpGet("mine")]
    [Authorize(Policy = PolicyNames.Organizer)]
    public async Task<PageResult<EventListItemDto>> ListMine([FromQuery] ListMyEventsQuery query, CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        return result;
    }

    // Admin: overview of all events of all organizers (read only). "GET /Events" stays free for the public list.
    [HttpGet("all")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<PageResult<EventListItemDto>> ListAll([FromQuery] ListAllEventsQuery query, CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        return result;
    }

    // Public (no login): details of a published upcoming event with the seat map (404 for any other event).
    [HttpGet("{id:int}/details")]
    [AllowAnonymous]
    public async Task<GetPublicEventDetailsQueryDto> GetPublicDetails(int id, CancellationToken ct)
    {
        var result = await sender.Send(new GetPublicEventDetailsQuery { Id = id }, ct);
        return result;
    }

    // Organizer: details of an own event (404 for somebody else's event).
    [HttpGet("{id:int}")]
    [Authorize(Policy = PolicyNames.Organizer)]
    public async Task<GetMyEventByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        var result = await sender.Send(new GetMyEventByIdQuery { Id = id }, ct);
        return result;
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.Organizer)]
    public async Task<ActionResult<int>> Create(CreateEventCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = PolicyNames.Organizer)]
    public async Task Update(int id, UpdateEventCommand command, CancellationToken ct)
    {
        // ID from the route takes precedence
        command.Id = id;
        await sender.Send(command, ct);
        // no return -> 204 No Content
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = PolicyNames.Organizer)]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteEventCommand { Id = id }, ct);
        // no return -> 204 No Content
    }

    /// <summary>
    /// Uploads or replaces the event image: <c>multipart/form-data</c> with the field <c>file</c>
    /// (JPEG, PNG or WEBP, at most 2 MB). The previous image is deleted.
    /// </summary>
    [HttpPost("{id:int}/image")]
    [Authorize(Policy = PolicyNames.Organizer)]
    [RequestSizeLimit(UploadEventImageCommand.MaxRequestSizeBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = UploadEventImageCommand.MaxRequestSizeBytes)]
    public async Task<UploadEventImageCommandDto> UploadImage(int id, IFormFile? file, CancellationToken ct)
    {
        // IFormFile stays in the API layer: the command gets plain bytes and the declared content type.
        var command = new UploadEventImageCommand
        {
            Id = id,
            Content = file is null ? [] : await ReadAllBytesAsync(file, ct),
            ContentType = file?.ContentType ?? string.Empty
        };

        var result = await sender.Send(command, ct);
        return result;
    }

    [HttpDelete("{id:int}/image")]
    [Authorize(Policy = PolicyNames.Organizer)]
    public async Task DeleteImage(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteEventImageCommand { Id = id }, ct);
        // no return -> 204 No Content
    }

    private static async Task<byte[]> ReadAllBytesAsync(IFormFile file, CancellationToken ct)
    {
        using var buffer = new MemoryStream();
        await file.CopyToAsync(buffer, ct);
        return buffer.ToArray();
    }
}