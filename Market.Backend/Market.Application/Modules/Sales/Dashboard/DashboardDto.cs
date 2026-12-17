using Market.Domain.Entities.Catalog;

namespace Market.Application.Modules.Sales.Dashboard;

/// <summary>Statistics for the dashboard. Money is in KM (the base currency).</summary>
public sealed class DashboardDto
{
    public required DashboardTotalsDto Totals { get; init; }
    public required List<DashboardEventDto> Events { get; init; }
}

public sealed class DashboardTotalsDto
{
    public required int EventCount { get; init; }
    public required int Capacity { get; init; }
    public required int TicketsSold { get; init; }
    public required int TicketsUsed { get; init; }
    public required decimal OccupancyPercent { get; init; }
    public required decimal RevenueBase { get; init; }
    public required decimal RefundedBase { get; init; }
}

public sealed class DashboardEventDto
{
    public required int EventId { get; init; }
    public required string Title { get; init; }
    public required DateTime StartsAtUtc { get; init; }
    public required EventStatus Status { get; init; }
    public required string VenueName { get; init; }
    public required string OrganizerName { get; init; }

    /// <summary>Enabled seats of the venue.</summary>
    public required int Capacity { get; init; }

    /// <summary>Sold seats (active, paid tickets).</summary>
    public required int TicketsSold { get; init; }

    /// <summary>Tickets that were scanned at the entrance.</summary>
    public required int TicketsUsed { get; init; }
    public required decimal OccupancyPercent { get; init; }

    /// <summary>Money that stayed after the refunds (payments with the status Succeeded), in KM.</summary>
    public required decimal RevenueBase { get; init; }

    /// <summary>Money that was given back, in KM.</summary>
    public required decimal RefundedBase { get; init; }
}