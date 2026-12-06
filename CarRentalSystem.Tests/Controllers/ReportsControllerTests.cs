using CarRentalSystem.API.Controllers;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.DTOs.Reports;
using CarRentalSystem.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CarRentalSystem.Tests.Controllers;

public class ReportsControllerTests
{
    private readonly Mock<IReportService>
        _reportServiceMock;

    private readonly Mock<ILogger<ReportsController>>
        _loggerMock;

    private readonly ReportsController
        _controller;

    public ReportsControllerTests()
    {
        _reportServiceMock =
            new Mock<IReportService>();

        _loggerMock =
            new Mock<ILogger<ReportsController>>();

        _controller =
            new ReportsController(
                _reportServiceMock.Object,
                _loggerMock.Object);
    }

    [Fact]
    public async Task GetDashboardSummary_ReturnsOk()
    {
        DashboardSummaryDto summary =
            new DashboardSummaryDto();

        _reportServiceMock
            .Setup(x => x.GetDashboardSummaryAsync())
            .ReturnsAsync(summary);

        IActionResult result =
            await _controller.GetDashboardSummary();

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetCarProfitability_ReturnsOk()
    {
        List<CarProfitabilityDto> profitability =
            new List<CarProfitabilityDto>();

        _reportServiceMock
            .Setup(x => x.GetCarProfitabilityAsync())
            .ReturnsAsync(profitability);

        IActionResult result =
            await _controller.GetCarProfitability();

        Assert.IsType<OkObjectResult>(result);
    }
}