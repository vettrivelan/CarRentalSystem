using CarRentalSystem.API.Services.Cars;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CarRentalSystem.Core.Constants;


namespace CarRentalSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]

[Authorize]

/// <summary>
/// Manages car-related operations.
/// </summary>
public class CarsController : ControllerBase
{
    private readonly ICarService _carService;
    private readonly ILogger<CarsController> _logger;
    private readonly IFileStorageService _fileStorageService;

    /// <summary>
    /// Initializes a new instance of the CarsController.
    /// </summary>
    /// <param name="carService">Car service.</param>
    /// <param name="logger">Logger instance.</param>
    /// <param name="fileStorageService">File storage service.</param>

    public CarsController(
    ICarService carService,
    ILogger<CarsController> logger,
    IFileStorageService fileStorageService)
    {
        _carService = carService;
        _logger = logger;
        _fileStorageService = fileStorageService;
    }

    /// <summary>
    /// Get all cars
    /// </summary>
    /// <returns>Returns all cars</returns>
    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(
    typeof(IEnumerable<CarListDto>),
    StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCars(
    [FromQuery] bool? isAvailable)
    {
        _logger.LogInformation(
            "Fetching cars");

        IEnumerable<CarListDto> cars =
            await _carService.GetCarsAsync(
                isAvailable);

        _logger.LogInformation(
            "Retrieved cars successfully");

        return Ok(cars);
    }

    /// <summary>
    /// Get car by Id
    /// </summary>
    /// <param name="id">Car Id</param>
    /// <returns>Returns car details</returns>
    [AllowAnonymous]
    [HttpGet("{id}")]
    [ProducesResponseType(
        typeof(CarDetailsDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ErrorResponseDto),
        StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCar(int id)
    {
        CarDetailsDto car =
            await _carService.GetCarByIdAsync(id);

        _logger.LogInformation(
            "Retrieved CarId={CarId}",
            id);

        return Ok(car);
    }


    /// <summary>
    /// Get popular cars
    /// </summary>
    /// <returns>Returns popular cars</returns>
    [AllowAnonymous]
    [HttpGet("popular")]
    [ProducesResponseType(
    typeof(IEnumerable<CarPopularityDto>),
    StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPopularCars()
    {
        _logger.LogInformation(
            "Fetching popular cars");

        IEnumerable<CarPopularityDto> cars =
            await _carService.GetPopularCarsAsync();

        return Ok(cars);
    }

    /// <summary>
    /// Add a new car
    /// </summary>
    /// <param name="carDto">Car details</param>
    /// <returns>Created car details</returns>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(
        typeof(CarCreatedResponseDto),
        StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ErrorResponseDto),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ErrorResponseDto),
        StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(
        typeof(ErrorResponseDto),
        StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> AddCar(
        CreateCarDto carDto)
    {
        _logger.LogInformation(
            "Adding new car");

        CarCreatedResponseDto response =
            await _carService.AddCarAsync(carDto);

        _logger.LogInformation(
            "Car added successfully");

        return CreatedAtAction(
            nameof(GetCar),
            new { id = response.Id },
            response);
    }

    /// <summary>
    /// Update an existing car
    /// </summary>
    /// <param name="id">Car Id</param>
    /// <param name="carDto">Updated car details</param>
    /// <returns>No content if updated successfully</returns>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(
        typeof(SuccessResponseDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ErrorResponseDto),
        StatusCodes.Status404NotFound)]
    [ProducesResponseType(
        typeof(ErrorResponseDto),
        StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(
        typeof(ErrorResponseDto),
        StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateCar(
        int id,
        UpdateCarDto carDto)
    {
        _logger.LogInformation(
            "Updating CarId={CarId}",
            id);

        await _carService.UpdateCarAsync(
            id,
            carDto);

        _logger.LogInformation(
            "Car updated successfully. CarId={CarId}",
            id);

        return Ok(new SuccessResponseDto
        {
            Message = ApiMessages.CarUpdatedSuccessfully
        });
    }

    /// <summary>
    /// Upload a car image
    /// </summary>
    /// <param name="request">Image file</param>
    /// <returns>Uploaded image URL</returns>
    [HttpPost("upload-image")]
    [Authorize(Roles = "Admin")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(
        typeof(UploadImageResponseDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ErrorResponseDto),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ErrorResponseDto),
        StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(
        typeof(ErrorResponseDto),
        StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UploadImage(
        [FromForm] UploadImageDto request)
    {
        IFormFile file = request.File;

        if (file == null || file.Length == 0)
        {

            _logger.LogWarning(
                "Image upload failed. No file provided.");

            return BadRequest(
                ApiMessages.NoFileUploaded);
        }

        string imageUrl =
            await _fileStorageService
                .UploadImageAsync(file);


        _logger.LogInformation(
            "Image uploaded successfully: {FileName}",
            file.FileName);

        UploadImageResponseDto response =
            new()
            {
                ImageUrl = imageUrl,
                Message = ApiMessages.ImageUploadedSuccessfully
            };

        return Ok(response);
    }

    /// <summary>
    /// Delete a car
    /// </summary>
    /// <param name="id">Car Id</param>
    /// <returns>No content if deleted successfully</returns>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(
        typeof(SuccessResponseDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ErrorResponseDto),
        StatusCodes.Status404NotFound)]
    [ProducesResponseType(
        typeof(ErrorResponseDto),
        StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(
        typeof(ErrorResponseDto),
        StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteCar(int id)
    {
        _logger.LogInformation(
            "Deleting CarId={CarId}",
            id);

        await _carService.DeleteCarAsync(id);

        _logger.LogInformation(
            "Car deleted successfully. CarId={CarId}",
            id);

        return Ok(new SuccessResponseDto
        {
            Message = ApiMessages.CarDeletedSuccessfully
        });
    }
} 