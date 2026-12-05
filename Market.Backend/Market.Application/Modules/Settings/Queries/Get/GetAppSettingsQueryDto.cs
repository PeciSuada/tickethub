namespace Market.Application.Modules.Settings.Queries.Get;

public sealed class GetAppSettingsQueryDto
{
    public required int ReservationDurationMinutes { get; init; }
    public required int RefundDeadlineDays { get; init; }
    public required int MaxSeatsPerReservation { get; init; }

    /// <summary>
    /// Read only: the exchange rates are relative to the base currency.
    /// </summary>
    public required string BaseCurrency { get; init; }
}