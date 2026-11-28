namespace Market.Application.Modules.Organizers.Commands.UpdateMine;

public sealed class UpdateMyOrganizerProfileCommandHandler(IAppDbContext context, IAppCurrentUser currentUser)
    : IRequestHandler<UpdateMyOrganizerProfileCommand, Unit>
{
    public async Task<Unit> Handle(UpdateMyOrganizerProfileCommand request, CancellationToken ct)
    {
        // The profile is always found by the user from the token, never by an id from the request,
        // so an organizer cannot change somebody else's profile.
        int userId = currentUser.UserId
            ?? throw new InvalidOperationException("Korisnik nije prijavljen.");

        var profile = await OrganizerProfileProvider.GetOrCreateAsync(context, userId, ct);

        profile.DisplayName = request.DisplayName.Trim();
        profile.Description = NullIfEmpty(request.Description);
        profile.ContactEmail = NullIfEmpty(request.ContactEmail);
        profile.PhoneNumber = NullIfEmpty(request.PhoneNumber);
        profile.WebsiteUrl = NullIfEmpty(request.WebsiteUrl);

        await context.SaveChangesAsync(ct);

        return Unit.Value;
    }

    private static string? NullIfEmpty(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}