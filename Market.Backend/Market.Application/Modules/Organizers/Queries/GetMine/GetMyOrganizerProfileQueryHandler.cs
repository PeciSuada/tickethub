namespace Market.Application.Modules.Organizers.Queries.GetMine;

public sealed class GetMyOrganizerProfileQueryHandler(IAppDbContext context, IAppCurrentUser currentUser)
    : IRequestHandler<GetMyOrganizerProfileQuery, GetMyOrganizerProfileQueryDto>
{
    public async Task<GetMyOrganizerProfileQueryDto> Handle(
        GetMyOrganizerProfileQuery request, CancellationToken ct)
    {
        // The controller requires the Organizer policy, so the user id is always in the token.
        int userId = currentUser.UserId
            ?? throw new InvalidOperationException("Korisnik nije prijavljen.");

        var profile = await OrganizerProfileProvider.GetOrCreateAsync(context, userId, ct);

        return new GetMyOrganizerProfileQueryDto
        {
            Id = profile.Id,
            DisplayName = profile.DisplayName,
            Description = profile.Description,
            ContactEmail = profile.ContactEmail,
            PhoneNumber = profile.PhoneNumber,
            WebsiteUrl = profile.WebsiteUrl,
            UserEmail = currentUser.Email ?? string.Empty
        };
    }
}