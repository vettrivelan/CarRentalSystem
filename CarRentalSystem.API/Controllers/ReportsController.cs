using CarRentalSystem.Core.Common.Constants;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.DTOs.Reports;
using CarRentalSystem.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalSystem.API.Controllers;

/// <summary>
/// Provides reporting and analytics endpoints for administrators.
/// </summary>
[Authorize(Roles = Roles.Admin)]
[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;
    private readonly ILogger<ReportsController> _logger;

    /// <summary>
    /// Initializes a new instance of the ReportsController.
    /// </summary>
    /// <param name="reportService">
    /// Report service.
    /// </param>
    /// <param name="logger">
    /// Logger instance.
    /// </param>
    public ReportsController(
    IReportService reportService,
    ILogger<ReportsController> logger)
    {
        _reportService = reportService;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves dashboard summary statistics.
    /// </summary>
    [HttpGet("dashboard-summary")]
    [ProducesResponseType(typeof(DashboardSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetDashboardSummary()
    {
        _logger.LogInformation(
            "Dashboard summary report generated successfully");

        DashboardSummaryDto result =
            await _reportService.GetDashboardSummaryAsync();

        _logger.LogInformation(
            "Dashboard summary report generated successfully");

        return Ok(result);
    }

    /// <summary>
    /// Retrieves profitability statistics for all cars.
    /// </summary>
    [HttpGet("car-profitability")]
    [ProducesResponseType(typeof(IEnumerable<CarProfitabilityDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetCarProfitability()
    {
        _logger.LogInformation(
            "Generating car profitability report");

        IEnumerable<CarProfitabilityDto> result =
            await _reportService.GetCarProfitabilityAsync();

        _logger.LogInformation(
            "Car profitability report generated successfully");

        return Ok(result);
    }
}