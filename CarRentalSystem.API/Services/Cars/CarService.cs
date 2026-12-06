using AutoMapper;
using CarRentalSystem.Core.Common.Exceptions;
using CarRentalSystem.Core.Common.Constants;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Interfaces;
using Microsoft.Extensions.Logging;
using CarRentalSystem.Core.Constants;

namespace CarRentalSystem.API.Services.Cars;

/// <summary>
/// Provides business logic for car management operations.
/// </summary>
public class CarService : ICarService
{
    private readonly ICarRepository _carRepository;
    private readonly ILogger<CarService> _logger;
    private readonly IMapper _mapper;

    /// <summary>
    /// Initializes a new instance of the CarService.
    /// </summary>
    /// <param name="carRepository">Car repository.</param>
    /// <param name="logger">Logger instance.</param>
    /// <param name="mapper">AutoMapper instance.</param>
    public CarService(
    ICarRepository carRepository,
    ILogger<CarService> logger,
    IMapper mapper)
    {
        _carRepository = carRepository;
        _logger = logger;
        _mapper = mapper;
    }

    /// <summary>
    /// Retrieves cars with optional availability filtering.
    /// </summary>
    /// <param name="isAvailable">
    /// Availability filter.
    /// </param>
    /// <returns>Collection of cars.</returns>
    public async Task<IEnumerable<CarListDto>> GetCarsAsync(
        bool? isAvailable)
    {

        _logger.LogInformation(
            "Retrieving cars. Availability filter {IsAvailable}",
            isAvailable);

        IEnumerable<Car> cars =
            await _carRepository.GetAllAsync();

        if (isAvailable.HasValue)
        {
            cars = cars.Where(c =>
                c.IsAvailable == isAvailable.Value);
        }

        return _mapper.Map<IEnumerable<CarListDto>>(
            cars);
    }

    /// <summary>
    /// Retrieves a car by its identifier.
    /// </summary>
    /// <param name="id">Car identifier.</param>
    /// <returns>Car details.</returns>
    public async Task<CarDetailsDto> GetCarByIdAsync(int id)
    {
        _logger.LogInformation(
            "Retrieving car with Id {CarId}",
            id);

        Car? car =
            await _carRepository.GetByIdAsync(id);

        if (car == null)
        {
            _logger.LogWarning(
                "Car not found. Id {CarId}",
                id);

            throw new NotFoundException(
                CarMessages.CarNotFound);
        }

        return _mapper.Map<CarDetailsDto>(car);
    }


    /// <summary>
    /// Retrieves the most popular cars.
    /// </summary>
    /// <returns>Collection of popular cars.</returns>
    public async Task<IEnumerable<CarPopularityDto>> GetPopularCarsAsync()
    {
        _logger.LogInformation(
            "Retrieving popular cars");

        IEnumerable<Car> cars =
            await _carRepository.GetPopularCarsAsync();

        return _mapper.Map<
            IEnumerable<CarPopularityDto>>(
            cars);
    }

    /// <summary>
    /// Adds a new car.
    /// </summary>
    /// <param name="carDto">Car information.</param>
    /// <returns>Created car response.</returns>
    public async Task<CarCreatedResponseDto> AddCarAsync(
        CreateCarDto carDto)
    {
        _logger.LogInformation(
            "Adding new car");

        bool registrationExists =
    await _carRepository
        .RegistrationNumberExistsAsync(
            carDto.RegistrationNumber);

        if (registrationExists)
        {
            _logger.LogWarning(
                "Registration number already exists. RegistrationNumber {RegistrationNumber}",
                carDto.RegistrationNumber);

            throw new BadRequestException(
                CarMessages.RegistrationNumberAlreadyExists);
        }

        Car car =
            _mapper.Map<Car>(carDto);

        await _carRepository.AddAsync(car);

        _logger.LogInformation(
            "Car added successfully");

        return new CarCreatedResponseDto
        {
            Id = car.Id,
            Make = car.Make,
            Model = car.Model,
            Message = ApiMessages.CarCreatedSuccessfully
        };
    }

    /// <summary>
    /// Updates an existing car.
    /// </summary>
    /// <param name="id">Car identifier.</param>
    /// <param name="carDto">Updated car information.</param>
    public async Task UpdateCarAsync(
        int id,
        UpdateCarDto carDto)
    {
        Car? existingCar =
            await _carRepository.GetByIdAsync(id);

        if (existingCar == null)
        {

            _logger.LogWarning(
                "Car not found for update. Id {CarId}",
                id);
            throw new NotFoundException(
                CarMessages.CarNotFound);
        }

        _mapper.Map(
            carDto,
            existingCar);

        await _carRepository.UpdateAsync(
            existingCar);

        _logger.LogInformation(
            "Car updated successfully. Id {CarId}",
            id);
    }

    /// <summary>
    /// Deletes a car.
    /// </summary>
    /// <param name="id">Car identifier.</param>
    public async Task DeleteCarAsync(int id)
    {
        Car? existingCar =
            await _carRepository.GetByIdAsync(id);

        if (existingCar == null)
        {

            _logger.LogWarning(
                "Car not found for deletion. Id {CarId}",
                id);
            throw new NotFoundException(
                CarMessages.CarNotFound);
        }

        await _carRepository.DeleteAsync(id);

        _logger.LogInformation(
            "Car deleted successfully. Id {CarId}",
            id);
    }
}