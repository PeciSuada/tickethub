using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Catalog;

/// <summary>
/// Represents an event (concert, match, play) created by an organizer and held in a venue.
/// </summary>
public class EventEntity : BaseEntity
{
    /// <summary>
    /// Foreign key to the organizer who owns the event. Only this organizer can change it.
    /// </summary>
    public int OrganizerId { get; set; }

    /// <summary>
    /// The organizer who owns the event.
    /// </summary>
    public OrganizerEntity Organizer { get; set; } = null!;

    public int EventCategoryId { get; set; }
    public EventCategoryEntity EventCategory { get; set; } = null!;

    public int VenueId { get; set; }
    public VenueEntity Venue { get; set; } = null!;

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    /// <summary>
    /// Start of the event (UTC).
    /// </summary>
    public DateTime StartsAtUtc { get; set; }

    /// <summary>
    /// End of the event (UTC). Always after the start.
    /// </summary>
    public DateTime EndsAtUtc { get; set; }

    /// <summary>
    /// Relative URL of the uploaded poster, e.g. <c>/uploads/events/{guid}.webp</c>. (optional)
    /// Set only by the image upload endpoint; the client shows it as <c>apiUrl + imageUrl</c>.
    /// </summary>
    public string? ImageUrl { get; set; }

    public EventStatus Status { get; set; } = EventStatus.Draft;

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int TitleMaxLength = 150;
        public const int DescriptionMaxLength = 4000;
        public const int ImageUrlMaxLength = 500;
    }
}