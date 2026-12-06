using AutoMapper;
using CarRentalSystem.API.Services.Cars;
using CarRentalSystem.Core.Common.Exceptions;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CarRentalSystem.Tests.Services;

/// <summary>
/// Unit tests for CarService business logic.
/// Verifies car retrieval, creation, update,
/// and deletion operations.
/// </summary>

public class CarServiceTests
{
    private readonly Mock<ICarRepository> _carRepositoryMock;
    private readonly Mock<ILogger<CarService>> _loggerMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly CarService _carService;

    /// <summary>
    /// Initializes mocks and CarService instance for testing.
    /// </summary>

    public CarServiceTests()
    {
        _carRepositoryMock =
            new Mock<ICarRepository>();

        _loggerMock =
            new Mock<ILogger<CarService>>();

        _mapperMock =
            new Mock<IMapper>();

        _carService =
            new CarService(
                _carRepositoryMock.Object,
                _loggerMock.Object,
                _mapperMock.Object);
    }

    /// <summary>
    /// Verifies that GetCarByIdAsync returns car details
    /// when the specified car exists.
    /// </summary>

    [Fact]
    public async Task GetCarByIdAsync_ReturnsCarDetails_WhenCarExists()
    {
        // Arrange
        Car car = new Car
        {
            Id = 1,
            Make = "Toyota",
            Model = "Innova"
        };

        CarDetailsDto expectedDto =
            new CarDetailsDto
            {
                Id = 1,
                Make = "Toyota",
                Model = "Innova"
            };

        _carRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(car);

        _mapperMock
            .Setup(x => x.Map<CarDetailsDto>(car))
            .Returns(expectedDto);

        // Act
        CarDetailsDto result =
            await _carService.GetCarByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Toyota", result.Make);
        Assert.Equal("Innova", result.Model);

        _carRepositoryMock.Verify(
            x => x.GetByIdAsync(1),
            Times.Once);

        _mapperMock.Verify(
            x => x.Map<CarDetailsDto>(car),
            Times.Once);
    }

    /// <summary>
    /// Verifies that GetCarByIdAsync throws NotFoundException
    /// when the specified car does not exist.
    /// </summary>

    [Fact]
    public async Task GetCarByIdAsync_ThrowsNotFoundException_WhenCarDoesNotExist()
    {
        // Arrange
        _carRepositoryMock
            .Setup(x => x.GetByIdAsync(999))
            .ReturnsAsync((Car?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => _carService.GetCarByIdAsync(999));

        _carRepositoryMock.Verify(
            x => x.GetByIdAsync(999),
            Times.Once);
    }

    /// <summary>
    /// Verifies that AddCarAsync creates a new car
    /// and returns the created car details.
    /// </summary>

    [Fact]
    public async Task AddCarAsync_ReturnsCreatedResponse_WhenCarIsAdded()
    {
        CreateCarDto createCarDto = new CreateCarDto
        {
            Make = "Toyota",
            Model = "Innova",
            Year = 2025
        };

        Car car = new Car
        {
            Id = 1,
            Make = "Toyota",
            Model = "Innova"
        };

        _mapperMock
            .Setup(x => x.Map<Car>(createCarDto))
            .Returns(car);

        CarCreatedResponseDto result =
            await _carService.AddCarAsync(createCarDto);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Toyota", result.Make);

        _carRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Car>()),
            Times.Once);
    }

    /// <summary>
    /// Verifies that UpdateCarAsync updates the car
    /// when the specified car exists.
    /// </summary>

    [Fact]
    public async Task UpdateCarAsync_UpdatesCar_WhenCarExists()
    {
        int carId = 1;

        Car existingCar = new Car
        {
            Id = carId
        };

        UpdateCarDto updateCarDto =
            new UpdateCarDto();

        _carRepositoryMock
            .Setup(x => x.GetByIdAsync(carId))
            .ReturnsAsync(existingCar);

        await _carService.UpdateCarAsync(
            carId,
            updateCarDto);

        _carRepositoryMock.Verify(
            x => x.UpdateAsync(existingCar),
            Times.Once);
    }

    /// <summary>
    /// Verifies that UpdateCarAsync throws NotFoundException
    /// when the specified car does not exist.
    /// </summary>

    [Fact]
    public async Task UpdateCarAsync_ThrowsNotFoundException_WhenCarDoesNotExist()
    {
        int carId = 999;

        UpdateCarDto updateCarDto =
            new UpdateCarDto();

        _carRepositoryMock
            .Setup(x => x.GetByIdAsync(carId))
            .ReturnsAsync((Car?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _carService.UpdateCarAsync(
                carId,
                updateCarDto));
    }

    /// <summary>
    /// Verifies that DeleteCarAsync deletes the car
    /// when the specified car exists.
    /// </summary>

    [Fact]
    public async Task DeleteCarAsync_DeletesCar_WhenCarExists()
    {
        int carId = 1;

        Car existingCar = new Car
        {
            Id = carId
        };

        _carRepositoryMock
            .Setup(x => x.GetByIdAsync(carId))
            .ReturnsAsync(existingCar);

        await _carService.DeleteCarAsync(carId);

        _carRepositoryMock.Verify(
            x => x.DeleteAsync(carId),
            Times.Once);
    }

    /// <summary>
    /// Verifies that DeleteCarAsync throws NotFoundException
    /// when the specified car does not exist.
    /// </summary>


    [Fact]
    public async Task DeleteCarAsync_ThrowsNotFoundException_WhenCarDoesNotExist()
    {
        int carId = 999;

        _carRepositoryMock
            .Setup(x => x.GetByIdAsync(carId))
            .ReturnsAsync((Car?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _carService.DeleteCarAsync(carId));
    }
}