namespace Market.Application.Modules.Sales.Dashboard;

/// <summary>Small pure calculations of the dashboard (easy to test).</summary>
public static class DashboardMath
{
    /// <summary>Sold seats as a percent of the capacity, one decimal. 0 when there are no seats.</summary>
    public static decimal OccupancyPercent(int sold, int capacity)
    {
        if (capacity <= 0)
            return 0m;

        return Math.Round(sold * 100m / capacity, 1);
    }
}