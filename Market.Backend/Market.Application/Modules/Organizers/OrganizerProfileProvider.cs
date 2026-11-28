namespace Market.Application.Modules.Organizers;

/// <summary>
/// Finds the profile of an organizer user. The profile is created lazily on first access
/// (a new organizer account has no profile yet), pre-filled from the user account.
/// </summary>
internal static class OrganizerProfileProvider
{
    public static async Task<OrganizerEntity> GetOrCreateAsync(
        IAppDbContext context, int userId, CancellationToken ct)
    {
        var profile = await context.Organizers
            .FirstOrDefaultAsync(x => x.UserId == userId, ct);

        if (profile is not null)
            return profile;

        var user = await context.Users
            .FirstOrDefaultAsync(x => x.Id == userId, ct);

        if (user is null)
            throw new MarketNotFoundException($"Korisnik (ID={userId}) nije prona\u0111en.");

        profile = new OrganizerEntity
        {
            UserId = userId,
            DisplayName = $"{user.Firstname} {user.Lastname}".Trim(),
            ContactEmail = user.Email
        };

        context.Organizers.Add(profile);
        await context.SaveChangesAsync(ct);

        return profile;
    }
}