using CarRentalSystem.Core.DTOs;

namespace CarRentalSystem.API.Services.Cars;

/// <summary>
/// Defines business operations for car management.
/// </summary>
public interface ICarService
{
    /// <summary>
    /// Retrieves a car by identifier.
    /// </summary>
    /// <param name="id">Car identifier.</param>
    /// <returns>Car details.</returns>
    Task<CarDetailsDto> GetCarByIdAsync(int id);

    /// <summary>
    /// Retrieves cars with optional availability filtering.
    /// </summary>
    /// <param name="isAvailable">Availability filter.</param>
    /// <returns>Collection of cars.</returns>
    Task<IEnumerable<CarListDto>> GetCarsAsync(
        bool? isAvailable);

    /// <summary>
    /// Retrieves the most popular cars.
    /// </summary>
    /// <returns>Collection of popular cars.</returns>
    Task<IEnumerable<CarPopularityDto>> GetPopularCarsAsync();

    /// <summary>
    /// Adds a new car.
    /// </summary>
    /// <param name="carDto">Car information.</param>
    /// <returns>Created car response.</returns>
    Task<CarCreatedResponseDto> AddCarAsync(
        CreateCarDto carDto);

    /// <summary>
    /// Updates an existing car.
    /// </summary>
    /// <param name="id">Car identifier.</param>
    /// <param name="carDto">Updated car information.</param>
    Task UpdateCarAsync(
        int id,
        UpdateCarDto carDto);

    /// <summary>
    /// Deletes a car.
    /// </summary>
    /// <param name="id">Car identifier.</param>
    Task DeleteCarAsync(int id);
}