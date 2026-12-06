using CarRentalSystem.API.Services;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.DTOs.Reports;
using CarRentalSystem.Core.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CarRentalSystem.Tests.Services;

/// <summary>
/// Unit tests for ReportService business logic.
/// Verifies dashboard summary and car profitability
/// report generation.
/// </summary>

public class ReportServiceTests
{
    private readonly Mock<IReportRepository> _reportRepositoryMock;
    private readonly Mock<ILogger<ReportService>> _loggerMock;
    private readonly ReportService _reportService;

    /// <summary>
    /// Initializes mocks and ReportService instance for testing.
    /// </summary>
    public ReportServiceTests()
    {
        _reportRepositoryMock =
            new Mock<IReportRepository>();

        _loggerMock =
            new Mock<ILogger<ReportService>>();

        _reportService =
            new ReportService(
                _reportRepositoryMock.Object,
                _loggerMock.Object);
    }

    /// <summary>
    /// Verifies that GetDashboardSummaryAsync returns
    /// the dashboard summary report successfully.
    /// </summary>

    [Fact]
    public async Task GetDashboardSummaryAsync_ReturnsDashboardSummary()
    {
        // Arrange
        DashboardSummaryDto expected =
            new DashboardSummaryDto
            {
                TotalUsers = 10,
                TotalCars = 20,
                TotalBookings = 30,
                TotalRevenue = 5000,
                AvailableCars = 15,
                ActiveBookings = 5,
                CompletedBookings = 20,
                CancelledBookings = 5
            };

        _reportRepositoryMock
            .Setup(x => x.GetDashboardSummaryAsync())
            .ReturnsAsync(expected);

        // Act
        DashboardSummaryDto result =
            await _reportService.GetDashboardSummaryAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expected.TotalUsers, result.TotalUsers);
        Assert.Equal(expected.TotalCars, result.TotalCars);
        Assert.Equal(expected.TotalBookings, result.TotalBookings);

        _reportRepositoryMock.Verify(
            x => x.GetDashboardSummaryAsync(),
            Times.Once);
    }

    /// <summary>
    /// Verifies that GetCarProfitabilityAsync returns
    /// car profitability report data successfully.
    /// </summary>

    [Fact]
    public async Task GetCarProfitabilityAsync_ReturnsCarProfitability()
    {
        // Arrange
        IEnumerable<CarProfitabilityDto> expected =
        [
            new CarProfitabilityDto
            {
                CarId = 1,
                Make = "Toyota",
                Model = "Innova",
                TotalBookings = 10,
                TotalRevenue = 25000
            }
        ];

        _reportRepositoryMock
            .Setup(x => x.GetCarProfitabilityAsync())
            .ReturnsAsync(expected);

        // Act
        IEnumerable<CarProfitabilityDto> result =
            await _reportService.GetCarProfitabilityAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);

        CarProfitabilityDto car =
            result.First();

        Assert.Equal(1, car.CarId);
        Assert.Equal("Toyota", car.Make);
        Assert.Equal("Innova", car.Model);

        _reportRepositoryMock.Verify(
            x => x.GetCarProfitabilityAsync(),
            Times.Once);
    }
}