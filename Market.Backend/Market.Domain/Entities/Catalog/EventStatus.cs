namespace Market.Domain.Entities.Catalog;

/// <summary>
/// Life cycle of an event. Only published events are visible to buyers (public list comes in a later issue).
/// </summary>
public enum EventStatus
{
    /// <summary>
    /// Being prepared by the organizer, not visible to buyers.
    /// </summary>
    Draft = 0,

    /// <summary>
    /// Visible to buyers.
    /// </summary>
    Published = 1,

    /// <summary>
    /// Called off. A cancelled event cannot be changed any more.
    /// </summary>
    Cancelled = 2
}