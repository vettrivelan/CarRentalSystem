using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Interfaces;
using AutoMapper;

namespace CarRentalSystem.API.Services.Maintenance;

/// <summary>
/// Provides maintenance-related business operations.
/// </summary>
public class MaintenanceService : IMaintenanceService
{
    private readonly IMaintenanceRepository _maintenanceRepository;
    private readonly ILogger<MaintenanceService> _logger;
    private readonly IMapper _mapper;


    /// <summary>
    /// Initializes a new instance of the MaintenanceService.
    /// </summary>
    /// <param name="maintenanceRepository">
    /// Maintenance repository.
    /// </param>
    /// <param name="logger">
    /// Logger instance.
    /// </param>
    /// <param name="mapper">
    /// AutoMapper instance.
    /// </param>
    public MaintenanceService(
        IMaintenanceRepository maintenanceRepository,
        ILogger<MaintenanceService> logger,
        IMapper mapper)
    {
        _maintenanceRepository = maintenanceRepository;
        _logger = logger;
        _mapper = mapper;
    }

    /// <summary>
    /// Creates a new maintenance record.
    /// </summary>
    public async Task<MaintenanceResponseDto> CreateAsync(
    CreateMaintenanceDto dto)
    {
        _logger.LogInformation(
            "Creating maintenance record for CarId {CarId}",
            dto.CarId);

        MaintenanceRecord maintenance =
            _mapper.Map<MaintenanceRecord>(dto);

        maintenance.ServiceDate =
            DateTime.SpecifyKind(
                maintenance.ServiceDate,
                DateTimeKind.Utc);

        if (maintenance.NextServiceDate.HasValue)
        {
            maintenance.NextServiceDate =
                DateTime.SpecifyKind(
                    maintenance.NextServiceDate.Value,
                    DateTimeKind.Utc);
        }

        MaintenanceRecord result =
            await _maintenanceRepository
                .CreateAsync(maintenance);

        _logger.LogInformation(
            "Maintenance record created successfully. Id {MaintenanceId}",
            result.Id);

        return _mapper.Map<MaintenanceResponseDto>(
            result);
    }

    /// <summary>
    /// Retrieves all maintenance records.
    /// </summary>

    public async Task<IEnumerable<MaintenanceDto>> GetAllAsync()
    {
        _logger.LogInformation(
            "Retrieving all maintenance records");

        return await _maintenanceRepository
            .GetAllAsync();
    }

    /// <summary>
    /// Retrieves a maintenance record by identifier.
    /// </summary>

    public async Task<MaintenanceDto?> GetByIdAsync(int id)
    {
        _logger.LogInformation(
            "Retrieving maintenance record. Id {MaintenanceId}",
            id);

        return await _maintenanceRepository
            .GetByIdAsync(id);
    }

    /// <summary>
    /// Updates an existing maintenance record.
    /// </summary>

    public async Task<MaintenanceResponseDto?> UpdateAsync(
        int id,
        UpdateMaintenanceDto dto)
    {
        _logger.LogInformation(
            "Updating maintenance record. Id {MaintenanceId}",
            id);

        MaintenanceRecord? result =
            await _maintenanceRepository
                .UpdateAsync(id, dto);

        if (result == null)
        {
            return null;
        }

        _logger.LogInformation(
            "Maintenance record updated successfully. Id {MaintenanceId}",
            id);

        return _mapper.Map<MaintenanceResponseDto>(
            result);
    }

    /// <summary>
    /// Deletes a maintenance record.
    /// </summary>

    public async Task<bool> DeleteAsync(int id)
    {
        _logger.LogInformation(
            "Deleting maintenance record. Id {MaintenanceId}",
                id);

        bool deleted =
            await _maintenanceRepository
                .DeleteAsync(id);

        if (deleted)
        {
            _logger.LogInformation(
                "Maintenance record deleted successfully. Id {MaintenanceId}",
                id);
        }

        return deleted;
    }
}   