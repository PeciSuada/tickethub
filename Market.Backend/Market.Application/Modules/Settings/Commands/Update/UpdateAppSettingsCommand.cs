namespace Market.Application.Modules.Settings.Commands.Update;

/// <summary>
/// Changes the settings (admin). The base currency is not here on purpose: it cannot be changed.
/// </summary>
public sealed class UpdateAppSettingsCommand : IRequest<Unit>
{
    public int ReservationDurationMinutes { get; set; }
    public int RefundDeadlineDays { get; set; }
    public int MaxSeatsPerReservation { get; set; }
}