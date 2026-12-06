using CarRentalSystem.API.Controllers;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using CarRentalSystem.API.Services.Cars;

namespace CarRentalSystem.Tests.Controllers;

public class CarsControllerTests
{
    private readonly Mock<ICarService> _carServiceMock;
    private readonly Mock<IFileStorageService> _fileStorageServiceMock;
    private readonly Mock<ILogger<CarsController>> _loggerMock;
    private readonly CarsController _controller;

    public CarsControllerTests()
    {
        _carServiceMock =
            new Mock<ICarService>();

        _fileStorageServiceMock =
            new Mock<IFileStorageService>();

        _loggerMock =
            new Mock<ILogger<CarsController>>();

        _controller =
            new CarsController(
                _carServiceMock.Object,
                _loggerMock.Object,
                _fileStorageServiceMock.Object);
    }

    [Fact]
    public async Task GetCars_ReturnsOk()
    {
        List<CarListDto> cars =
            new();

        _carServiceMock
            .Setup(x => x.GetCarsAsync(null))
            .ReturnsAsync(cars);

        IActionResult result =
            await _controller.GetCars(null);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetCar_ReturnsOk()
    {
        CarDetailsDto car =
            new();

        _carServiceMock
            .Setup(x => x.GetCarByIdAsync(1))
            .ReturnsAsync(car);

        IActionResult result =
            await _controller.GetCar(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetPopularCars_ReturnsOk()
    {
        List<CarPopularityDto> cars =
            new();

        _carServiceMock
            .Setup(x => x.GetPopularCarsAsync())
            .ReturnsAsync(cars);

        IActionResult result =
            await _controller.GetPopularCars();

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task AddCar_ReturnsCreated()
    {
        CreateCarDto dto =
            new();

        CarCreatedResponseDto response =
            new()
            {
                Id = 1
            };

        _carServiceMock
            .Setup(x => x.AddCarAsync(dto))
            .ReturnsAsync(response);

        IActionResult result =
            await _controller.AddCar(dto);

        Assert.IsType<CreatedAtActionResult>(result);
    }

    [Fact]
    public async Task UpdateCar_ReturnsOk()
    {
        UpdateCarDto dto =
            new();

        IActionResult result =
            await _controller.UpdateCar(
                1,
                dto);

        Assert.IsType<OkObjectResult>(result);

        _carServiceMock.Verify(
            x => x.UpdateCarAsync(1, dto),
            Times.Once);
    }

    [Fact]
    public async Task UploadImage_ReturnsBadRequest_WhenFileMissing()
    {
        UploadImageDto dto =
            new();

        IActionResult result =
            await _controller.UploadImage(dto);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task UploadImage_ReturnsOk_WhenFileExists()
    {
        Mock<IFormFile> fileMock =
            new Mock<IFormFile>();

        fileMock.Setup(f => f.Length)
            .Returns(100);

        fileMock.Setup(f => f.FileName)
            .Returns("car.jpg");

        UploadImageDto dto =
            new()
            {
                File = fileMock.Object
            };

        _fileStorageServiceMock
            .Setup(x => x.UploadImageAsync(
                fileMock.Object))
            .ReturnsAsync(
                "https://test.com/car.jpg");

        IActionResult result =
            await _controller.UploadImage(dto);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task DeleteCar_ReturnsOk()
    {
        IActionResult result =
            await _controller.DeleteCar(1);

        Assert.IsType<OkObjectResult>(result);

        _carServiceMock.Verify(
            x => x.DeleteCarAsync(1),
            Times.Once);
    }
}