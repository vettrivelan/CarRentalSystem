using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.DTOs.Reports;
using CarRentalSystem.Core.Interfaces;

namespace CarRentalSystem.API.Services;

/// <summary>
/// Provides reporting operations for dashboard and profitability analytics.
/// </summary>
public class ReportService : IReportService
{

    private readonly IReportRepository _reportRepository;
    private readonly ILogger<ReportService> _logger;

    /// <summary>
    /// Initializes a new instance of the ReportService.
    /// </summary>
    /// <param name="reportRepository">
    /// Report repository.
    /// </param>
    /// <param name="logger">
    /// Logger instance.
    /// </param>
    public ReportService(
        IReportRepository reportRepository,
        ILogger<ReportService> logger)
    {
        _reportRepository = reportRepository;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves dashboard summary statistics.
    /// </summary>
    public async Task<DashboardSummaryDto>
    GetDashboardSummaryAsync()
    {
        _logger.LogInformation(
            "Getting dashboard summary report");

        DashboardSummaryDto result =
            await _reportRepository
                .GetDashboardSummaryAsync();

        _logger.LogInformation(
            "Dashboard summary report retrieved successfully");

        return result;
    }

    /// <summary>
    /// Retrieves profitability details for all cars.
    /// </summary>
    public async Task<IEnumerable<CarProfitabilityDto>>
    GetCarProfitabilityAsync()
    {
        _logger.LogInformation(
            "Getting car profitability report");

        IEnumerable<CarProfitabilityDto> result =
            await _reportRepository
                .GetCarProfitabilityAsync();

        _logger.LogInformation(
            "Car profitability report retrieved successfully");

        return result;
    }
}