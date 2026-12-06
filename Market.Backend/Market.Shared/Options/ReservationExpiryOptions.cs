using System.ComponentModel.DataAnnotations;

namespace Market.Shared.Options;

/// <summary>
/// "ReservationExpiry" section: the background job that releases the seats of expired reservations.
/// </summary>
public sealed class ReservationExpiryOptions
{
    public const string SectionName = "ReservationExpiry";

    /// <summary>
    /// false = the job is not started (expired reservations are then released only when somebody reserves seats of the same event).
    /// </summary>
    public bool Enabled { get; init; } = true;

    /// <summary>
    /// How often the job looks for expired reservations (seconds).
    /// </summary>
    [Range(5, 3600)]
    public int IntervalSeconds { get; init; } = 30;
}