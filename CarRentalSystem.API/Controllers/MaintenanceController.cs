using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CarRentalSystem.Core.Constants;
using CarRentalSystem.Core.Common.Constants;

namespace CarRentalSystem.API.Controllers;

/// <summary>
/// Provides endpoints for managing vehicle maintenance records.
/// Only administrators can access these endpoints.
/// </summary>
[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = Roles.Admin)]
public class MaintenanceController : ControllerBase
{
    private readonly IMaintenanceService _maintenanceService;
    private readonly ILogger<MaintenanceController> _logger;

    /// <summary>
    /// Initializes a new instance of the MaintenanceController.
    /// </summary>
    /// <param name="maintenanceService">
    /// Maintenance service.
    /// </param>
    /// <param name="logger">
    /// Logger instance.
    /// </param>
    public MaintenanceController(
        IMaintenanceService maintenanceService,
        ILogger<MaintenanceController> logger)
    {
        _maintenanceService = maintenanceService;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new maintenance record.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(MaintenanceResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create(
        CreateMaintenanceDto dto)
    {
        _logger.LogInformation(
            "Creating maintenance record");

        MaintenanceResponseDto result =
            await _maintenanceService.CreateAsync(dto);

        _logger.LogInformation(
            "Maintenance record created successfully");

        return Ok(result);
    }

    /// <summary>
    /// Retrieves all maintenance records.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<MaintenanceDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation(
            "Retrieving all maintenance records");

        IEnumerable<MaintenanceDto> result =
            await _maintenanceService.GetAllAsync();

        return Ok(result);
    }

    /// <summary>
    /// Retrieves a maintenance record by id.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(MaintenanceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInformation(
            "Retrieving maintenance record. Id {MaintenanceId}",
            id);

        MaintenanceDto? result =
            await _maintenanceService.GetByIdAsync(id);

        if (result == null)
        {
            _logger.LogWarning(
                "Maintenance record not found. Id {MaintenanceId}",
                id);

            return NotFound(new ErrorResponseDto
            {
                Message = MaintenanceMessages.MaintenanceNotFound
            });
        }

        return Ok(result);
    }

    /// <summary>
    /// Updates an existing maintenance record.
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(MaintenanceResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update(
    int id,
    UpdateMaintenanceDto dto)
    {
        _logger.LogInformation(
            "Updating maintenance record. Id {MaintenanceId}",
            id);

        MaintenanceResponseDto? result =
            await _maintenanceService.UpdateAsync(id, dto);

        if (result == null)
        {
            _logger.LogWarning(
                "Maintenance record not found for update. Id {MaintenanceId}",
                id);

            return NotFound(new ErrorResponseDto
            {
                Message = MaintenanceMessages.MaintenanceNotFound
            });
        }

        _logger.LogInformation(
            "Maintenance record updated successfully. Id {MaintenanceId}",
            id);

        return Ok(result);
    }

    /// <summary>
    /// Deletes a maintenance record.
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(MessageResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(int id)
    {
        _logger.LogInformation(
            "Deleting maintenance record. Id {MaintenanceId}",
            id);

        bool result =
            await _maintenanceService.DeleteAsync(id);

        if (!result)
        {
            _logger.LogWarning(
                "Maintenance record not found for deletion. Id {MaintenanceId}",
                id);

            return NotFound(new ErrorResponseDto
            {
                Message = MaintenanceMessages.MaintenanceNotFound
            });
        }

        _logger.LogInformation(
            "Maintenance record deleted successfully. Id {MaintenanceId}",
            id);

        return Ok(new MessageResponseDto
        {
            Message = MaintenanceMessages.MaintenanceDeletedSuccessfully
        });
    }
}