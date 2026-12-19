using System.Globalization;

namespace Market.Application.Common;

/// <summary>
/// Regional format of numbers and dates in texts that the backend writes for users (messages, CSV).
/// The application always uses the Bosnian format: 1.234,56 and 19.10.2026 14:30.
/// It does not depend on the culture of the server, so the text is the same on every machine.
/// </summary>
public static class RegionalFormat
{
    private static readonly NumberFormatInfo NumberFormat = new()
    {
        NumberDecimalSeparator = ",",
        NumberGroupSeparator = "."
    };

    public static string Number(decimal value, int decimals = 2) =>
        value.ToString("N" + decimals.ToString(CultureInfo.InvariantCulture), NumberFormat);

    public static string Date(DateTime value) => value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);

    public static string DateAndTime(DateTime value) => value.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);
}