namespace Market.Domain.Entities.Settings;

/// <summary>
/// Names of the settings. The default values are in the migration (see StaticDataSeeder).
/// </summary>
public static class AppSettingKeys
{
    /// <summary>
    /// How long the seats stay reserved while the buyer has not paid (minutes).
    /// </summary>
    public const string ReservationDurationMinutes = "Reservation.DurationMinutes";

    /// <summary>
    /// A refund is possible until this many days before the start of the event.
    /// </summary>
    public const string RefundDeadlineDays = "Refund.DeadlineDays";

    /// <summary>
    /// How many seats can be chosen and reserved at once.
    /// </summary>
    public const string MaxSeatsPerReservation = "Reservation.MaxSeats";

    /// <summary>
    /// Currency of the prices (ISO code). The exchange rates are relative to it, so it is read only on the screen.
    /// </summary>
    public const string BaseCurrency = "Finance.BaseCurrency";
}