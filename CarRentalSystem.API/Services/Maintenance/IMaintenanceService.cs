using CarRentalSystem.Core.DTOs;

namespace CarRentalSystem.Core.Interfaces;

public interface IMaintenanceService
{
    Task<MaintenanceResponseDto> CreateAsync(
        CreateMaintenanceDto dto);

    Task<IEnumerable<MaintenanceDto>> GetAllAsync();

    Task<MaintenanceDto?> GetByIdAsync(int id);

    Task<MaintenanceResponseDto?> UpdateAsync(
        int id,
        UpdateMaintenanceDto dto);

    Task<bool> DeleteAsync(int id);
}