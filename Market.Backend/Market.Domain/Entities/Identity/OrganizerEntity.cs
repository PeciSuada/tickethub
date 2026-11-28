using Market.Domain.Common;

namespace Market.Domain.Entities.Identity;

/// <summary>
/// Public profile of an organizer. Exactly one profile belongs to one user with the Organizer role.
/// </summary>
public class OrganizerEntity : BaseEntity
{
    /// <summary>
    /// Foreign key to the user account this profile belongs to (one profile per user).
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// The user account (login, e-mail, role flags).
    /// </summary>
    public MarketUserEntity User { get; set; } = null!;

    /// <summary>
    /// Name shown to buyers (organization or artist name).
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    public string? Description { get; set; }
    public string? ContactEmail { get; set; }
    public string? PhoneNumber { get; set; }
    public string? WebsiteUrl { get; set; }

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int DisplayNameMaxLength = 150;
        public const int DescriptionMaxLength = 2000;
        public const int ContactEmailMaxLength = 200;
        public const int PhoneNumberMaxLength = 30;
        public const int WebsiteUrlMaxLength = 200;
    }
}