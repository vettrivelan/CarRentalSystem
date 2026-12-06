using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.DTOs.Reports;

namespace CarRentalSystem.Core.Interfaces;

/// <summary>
/// Provides data access operations for reports.
/// </summary>
public interface IReportRepository
{
    /// <summary>
    /// Retrieves dashboard summary statistics.
    /// </summary>
    Task<DashboardSummaryDto> GetDashboardSummaryAsync();

    /// <summary>
    /// Retrieves profitability details for all cars.
    /// </summary>
    Task<IEnumerable<CarProfitabilityDto>> GetCarProfitabilityAsync();
}