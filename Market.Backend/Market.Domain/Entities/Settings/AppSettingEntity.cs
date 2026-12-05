using Market.Domain.Common;

namespace Market.Domain.Entities.Settings;

/// <summary>
/// One application setting (key and value). The admin changes the values on the Settings screen;
/// the code that needs a value reads it from the database, so nothing is hardcoded.
/// The value is stored as text and converted by the reader (see AppSettingsReader in the Application layer).
/// </summary>
public class AppSettingEntity : BaseEntity
{
    /// <summary>
    /// Unique name of the setting, see <see cref="AppSettingKeys"/>.
    /// </summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// Value of the setting as text.
    /// </summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int KeyMaxLength = 100;
        public const int ValueMaxLength = 200;

        public const int ReservationDurationMinutesMin = 1;
        public const int ReservationDurationMinutesMax = 120;

        public const int RefundDeadlineDaysMin = 0;
        public const int RefundDeadlineDaysMax = 365;

        public const int MaxSeatsPerReservationMin = 1;
        public const int MaxSeatsPerReservationMax = 20;
    }
}