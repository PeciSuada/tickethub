using Market.Domain.Common;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Sales;

/// <summary>
/// A code that gives a percentage discount on the order. A code made by an organizer can be used only on his events,
/// a code made by the admin (no organizer) on any event. The rules are checked when the code is used (PromoCodeRules).
/// </summary>
public class PromoCodeEntity : BaseEntity
{
    /// <summary>
    /// The code the buyer types, always stored in upper case (unique).
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Discount in percent, 1 to 100.
    /// </summary>
    public int DiscountPercent { get; set; }

    /// <summary>
    /// First valid moment (UTC). Null = no start limit. (optional)
    /// </summary>
    public DateTime? ValidFromUtc { get; set; }

    /// <summary>
    /// Last valid DAY (UTC): the code works during the whole day. Null = no end limit. (optional)
    /// </summary>
    public DateTime? ValidToUtc { get; set; }

    /// <summary>
    /// How many times the code can be used. Null = unlimited. (optional)
    /// </summary>
    public int? MaxUses { get; set; }

    /// <summary>
    /// How many times the code was used (increased in the same transaction as the order).
    /// </summary>
    public int UsedCount { get; set; }

    public bool IsActive { get; set; } = true;

    /// <summary>
    /// The code works only for this event. Null = for every event of the owner. (optional)
    /// </summary>
    public int? EventId { get; set; }
    public EventEntity? Event { get; set; }

    /// <summary>
    /// The organizer who owns the code. Null = made by the admin, works for every event. (optional)
    /// </summary>
    public int? OrganizerId { get; set; }
    public OrganizerEntity? Organizer { get; set; }

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int CodeMinLength = 3;
        public const int CodeMaxLength = 30;
        public const string CodePattern = "^[A-Za-z0-9_-]+$";
        public const int DiscountMin = 1;
        public const int DiscountMax = 100;
        public const int MaxUsesMax = 1_000_000;
    }
}