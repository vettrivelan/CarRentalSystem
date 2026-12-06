using CarRentalSystem.Core.DTOs;

using CarRentalSystem.Core.DTOs.Reports;

namespace CarRentalSystem.Core.Interfaces;

/// <summary>
/// Provides reporting operations for dashboard and analytics.
/// </summary>
public interface IReportService
{
    /// <summary>
    /// Retrieves dashboard summary statistics.
    /// </summary>
    Task<DashboardSummaryDto> GetDashboardSummaryAsync();

    /// <summary>
    /// Retrieves profitability information for all cars.
    /// </summary>
    Task<IEnumerable<CarProfitabilityDto>> GetCarProfitabilityAsync();
}