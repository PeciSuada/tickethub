namespace Market.Application.Modules.Catalog.Events;

/// <summary>
/// Rules about choosing seats of an event. The value is a constant for now;
/// the settings issue replaces it with the value that the admin sets in the database.
/// </summary>
internal static class EventSeatRules
{
    /// <summary>
    /// How many seats a buyer can choose at once.
    /// </summary>
    public const int DefaultMaxSeatsPerSelection = 6;
}