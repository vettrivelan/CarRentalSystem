using AutoMapper;
using CarRentalSystem.API.Services.Maintenance;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CarRentalSystem.Tests.Services;

/// <summary>
/// Unit tests for MaintenanceService business logic.
/// Verifies maintenance record creation, retrieval,
/// update, and deletion operations.
/// </summary>

public class MaintenanceServiceTests
{
    private readonly Mock<IMaintenanceRepository> _maintenanceRepositoryMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ILogger<MaintenanceService>> _loggerMock;
    private readonly MaintenanceService _maintenanceService;

    /// <summary>
    /// Initializes mocks and MaintenanceService instance for testing.
    /// </summary>

    public MaintenanceServiceTests()
    {
        _maintenanceRepositoryMock =
            new Mock<IMaintenanceRepository>();

        _mapperMock =
            new Mock<IMapper>();

        _loggerMock =
            new Mock<ILogger<MaintenanceService>>();

        _maintenanceService =
            new MaintenanceService(
                _maintenanceRepositoryMock.Object,
                _loggerMock.Object,
                _mapperMock.Object);
    }

    /// <summary>
    /// Verifies that CreateAsync creates a maintenance record
    /// and returns the created maintenance details.
    /// </summary>

    [Fact]
    public async Task CreateAsync_ShouldCreateMaintenanceRecord()
    {
        var dto = new CreateMaintenanceDto
        {
            CarId = 1
        };

        var maintenance = new MaintenanceRecord
        {
            CarId = 1,
            ServiceDate = DateTime.UtcNow
        };

        var created = new MaintenanceRecord
        {
            Id = 1,
            CarId = 1,
            ServiceDate = DateTime.UtcNow
        };

        var response = new MaintenanceResponseDto
        {
            Id = 1
        };

        _mapperMock
            .Setup(x => x.Map<MaintenanceRecord>(dto))
            .Returns(maintenance);

        _maintenanceRepositoryMock
            .Setup(x => x.CreateAsync(It.IsAny<MaintenanceRecord>()))
            .ReturnsAsync(created);

        _mapperMock
            .Setup(x => x.Map<MaintenanceResponseDto>(created))
            .Returns(response);

        var result = await _maintenanceService.CreateAsync(dto);

        Assert.NotNull(result);

        _maintenanceRepositoryMock.Verify(
            x => x.CreateAsync(It.IsAny<MaintenanceRecord>()),
            Times.Once);
    }

    /// <summary>
    /// Verifies that GetAllAsync returns
    /// all maintenance records.
    /// </summary>

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllRecords()
    {
        var records = new List<MaintenanceDto>
    {
        new(),
        new()
    };

        _maintenanceRepositoryMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(records);

        var result =
            await _maintenanceService.GetAllAsync();

        Assert.Equal(2, result.Count());
    }

    /// <summary>
    /// Verifies that GetByIdAsync returns a maintenance record
    /// when the specified record exists.
    /// </summary>

    [Fact]
    public async Task GetByIdAsync_ShouldReturnRecord_WhenExists()
    {
        var record = new MaintenanceDto
        {
            Id = 1
        };

        _maintenanceRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(record);

        var result =
            await _maintenanceService.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
    }

    /// <summary>
    /// Verifies that GetByIdAsync returns null
    /// when the specified maintenance record does not exist.
    /// </summary>

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
    {
        _maintenanceRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((MaintenanceDto?)null);

        var result =
            await _maintenanceService.GetByIdAsync(1);

        Assert.Null(result);
    }

    /// <summary>
    /// Verifies that UpdateAsync updates an existing
    /// maintenance record successfully.
    /// </summary>

    [Fact]
    public async Task UpdateAsync_ShouldUpdateRecord()
    {
        var dto = new UpdateMaintenanceDto();

        var updated = new MaintenanceRecord
        {
            Id = 1
        };

        var response = new MaintenanceResponseDto
        {
            Id = 1
        };

        _maintenanceRepositoryMock
            .Setup(x => x.UpdateAsync(1, dto))
            .ReturnsAsync(updated);

        _mapperMock
            .Setup(x => x.Map<MaintenanceResponseDto>(updated))
            .Returns(response);

        var result =
            await _maintenanceService.UpdateAsync(1, dto);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
    }

    /// <summary>
    /// Verifies that UpdateAsync returns null
    /// when the specified maintenance record does not exist.
    /// </summary>

    [Fact]
    public async Task UpdateAsync_ShouldReturnNull_WhenNotFound()
    {
        var dto = new UpdateMaintenanceDto();

        _maintenanceRepositoryMock
            .Setup(x => x.UpdateAsync(1, dto))
            .ReturnsAsync((MaintenanceRecord?)null);

        var result =
            await _maintenanceService.UpdateAsync(1, dto);

        Assert.Null(result);
    }

    /// <summary>
    /// Verifies that DeleteAsync returns true
    /// when a maintenance record is deleted successfully.
    /// </summary>

    [Fact]
    public async Task DeleteAsync_ShouldReturnTrue_WhenDeleted()
    {
        _maintenanceRepositoryMock
            .Setup(x => x.DeleteAsync(1))
            .ReturnsAsync(true);

        var result =
            await _maintenanceService.DeleteAsync(1);

        Assert.True(result);
    }

    /// <summary>
    /// Verifies that DeleteAsync returns false
    /// when the specified maintenance record does not exist.
    /// </summary>

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenNotFound()
    {
        _maintenanceRepositoryMock
            .Setup(x => x.DeleteAsync(1))
            .ReturnsAsync(false);

        var result =
            await _maintenanceService.DeleteAsync(1);

        Assert.False(result);
    }

}