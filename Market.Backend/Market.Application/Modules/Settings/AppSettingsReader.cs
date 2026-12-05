using System.Globalization;
using Market.Domain.Entities.Settings;

namespace Market.Application.Modules.Settings;

/// <summary>
/// The values of the settings that the code uses.
/// </summary>
public sealed record AppSettingsValues(
    int ReservationDurationMinutes,
    int RefundDeadlineDays,
    int MaxSeatsPerReservation,
    string BaseCurrency);

/// <summary>
/// The only place that reads the settings from the database. Handlers and services call it
/// instead of using a number in the code (for example the reservation duration).
/// </summary>
public static class AppSettingsReader
{
    public static async Task<AppSettingsValues> GetAsync(IAppDbContext ctx, CancellationToken ct)
    {
        var values = await ctx.AppSettings
            .AsNoTracking()
            .ToDictionaryAsync(x => x.Key, x => x.Value, ct);

        return new AppSettingsValues(
            ReadInt(values, AppSettingKeys.ReservationDurationMinutes),
            ReadInt(values, AppSettingKeys.RefundDeadlineDays),
            ReadInt(values, AppSettingKeys.MaxSeatsPerReservation),
            ReadText(values, AppSettingKeys.BaseCurrency));
    }

    private static int ReadInt(Dictionary<string, string> values, string key)
    {
        if (!values.TryGetValue(key, out var text)
            || !int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number))
        {
            // The defaults are in the migration, so a missing or broken value is a configuration error, not a user error.
            throw new InvalidOperationException($"Postavka {key} nedostaje ili nije ispravna.");
        }

        return number;
    }

    private static string ReadText(Dictionary<string, string> values, string key)
    {
        if (!values.TryGetValue(key, out var text) || string.IsNullOrWhiteSpace(text))
            throw new InvalidOperationException($"Postavka {key} nedostaje.");

        return text;
    }
}