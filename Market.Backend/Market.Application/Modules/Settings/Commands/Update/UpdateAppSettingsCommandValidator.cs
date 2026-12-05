using Market.Domain.Entities.Settings;

namespace Market.Application.Modules.Settings.Commands.Update;

public sealed class UpdateAppSettingsCommandValidator : AbstractValidator<UpdateAppSettingsCommand>
{
    public UpdateAppSettingsCommandValidator()
    {
        const int minMinutes = AppSettingEntity.Constraints.ReservationDurationMinutesMin;
        const int maxMinutes = AppSettingEntity.Constraints.ReservationDurationMinutesMax;
        RuleFor(x => x.ReservationDurationMinutes)
            .InclusiveBetween(minMinutes, maxMinutes)
            .WithMessage($"Trajanje rezervacije mora biti izme\u0111u {minMinutes} i {maxMinutes} minuta.");

        const int minDays = AppSettingEntity.Constraints.RefundDeadlineDaysMin;
        const int maxDays = AppSettingEntity.Constraints.RefundDeadlineDaysMax;
        RuleFor(x => x.RefundDeadlineDays)
            .InclusiveBetween(minDays, maxDays)
            .WithMessage($"Rok za povrat mora biti izme\u0111u {minDays} i {maxDays} dana.");

        const int minSeats = AppSettingEntity.Constraints.MaxSeatsPerReservationMin;
        const int maxSeats = AppSettingEntity.Constraints.MaxSeatsPerReservationMax;
        RuleFor(x => x.MaxSeatsPerReservation)
            .InclusiveBetween(minSeats, maxSeats)
            .WithMessage($"Broj sjedi\u0161ta u rezervaciji mora biti izme\u0111u {minSeats} i {maxSeats}.");
    }
}