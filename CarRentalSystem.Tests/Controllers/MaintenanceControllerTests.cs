using CarRentalSystem.API.Controllers;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CarRentalSystem.Tests.Controllers;

public class MaintenanceControllerTests
{
    private readonly Mock<IMaintenanceService>
        _maintenanceServiceMock;

    private readonly Mock<ILogger<MaintenanceController>>
        _loggerMock;

    private readonly MaintenanceController
        _controller;

    public MaintenanceControllerTests()
    {
        _maintenanceServiceMock =
            new Mock<IMaintenanceService>();

        _loggerMock =
            new Mock<ILogger<MaintenanceController>>();

        _controller =
            new MaintenanceController(
                _maintenanceServiceMock.Object,
                _loggerMock.Object);
    }

    [Fact]
    public async Task Create_ReturnsOk()
    {
        CreateMaintenanceDto dto =
            new CreateMaintenanceDto();

        MaintenanceResponseDto response =
            new MaintenanceResponseDto();

        _maintenanceServiceMock
            .Setup(x => x.CreateAsync(dto))
            .ReturnsAsync(response);

        IActionResult result =
            await _controller.Create(dto);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetAll_ReturnsOk()
    {
        List<MaintenanceDto> records =
            new List<MaintenanceDto>();

        _maintenanceServiceMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(records);

        IActionResult result =
            await _controller.GetAll();

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenRecordExists()
    {
        MaintenanceDto record =
            new MaintenanceDto();

        _maintenanceServiceMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(record);

        IActionResult result =
            await _controller.GetById(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenRecordMissing()
    {
        _maintenanceServiceMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((MaintenanceDto?)null);

        IActionResult result =
            await _controller.GetById(1);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Update_ReturnsOk_WhenRecordExists()
    {
        UpdateMaintenanceDto dto =
            new UpdateMaintenanceDto();

        MaintenanceResponseDto response =
            new MaintenanceResponseDto();

        _maintenanceServiceMock
            .Setup(x => x.UpdateAsync(1, dto))
            .ReturnsAsync(response);

        IActionResult result =
            await _controller.Update(1, dto);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Update_ReturnsNotFound_WhenRecordMissing()
    {
        UpdateMaintenanceDto dto =
            new UpdateMaintenanceDto();

        _maintenanceServiceMock
            .Setup(x => x.UpdateAsync(1, dto))
            .ReturnsAsync((MaintenanceResponseDto?)null);

        IActionResult result =
            await _controller.Update(1, dto);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsOk_WhenRecordExists()
    {
        _maintenanceServiceMock
            .Setup(x => x.DeleteAsync(1))
            .ReturnsAsync(true);

        IActionResult result =
            await _controller.Delete(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenRecordMissing()
    {
        _maintenanceServiceMock
            .Setup(x => x.DeleteAsync(1))
            .ReturnsAsync(false);

        IActionResult result =
            await _controller.Delete(1);

        Assert.IsType<NotFoundObjectResult>(result);
    }
}

