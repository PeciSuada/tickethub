using System.Globalization;
using Market.Domain.Entities.Settings;

namespace Market.Application.Modules.Settings.Commands.Update;

public sealed class UpdateAppSettingsCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateAppSettingsCommand, Unit>
{
    public async Task<Unit> Handle(UpdateAppSettingsCommand request, CancellationToken ct)
    {
        var newValues = new Dictionary<string, int>
        {
            [AppSettingKeys.ReservationDurationMinutes] = request.ReservationDurationMinutes,
            [AppSettingKeys.RefundDeadlineDays] = request.RefundDeadlineDays,
            [AppSettingKeys.MaxSeatsPerReservation] = request.MaxSeatsPerReservation
        };

        var keys = newValues.Keys.ToList();
        var rows = await ctx.AppSettings
            .Where(x => keys.Contains(x.Key))
            .ToListAsync(ct);

        foreach (var key in keys)
        {
            var row = rows.FirstOrDefault(x => x.Key == key)
                ?? throw new MarketNotFoundException($"Postavka {key} nije prona\u0111ena.");

            row.Value = newValues[key].ToString(CultureInfo.InvariantCulture);
        }

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}