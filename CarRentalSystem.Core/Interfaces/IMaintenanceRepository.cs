using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;

namespace CarRentalSystem.Core.Interfaces;

/// <summary>
/// Provides data access operations for maintenance records.
/// </summary>
public interface IMaintenanceRepository
{
    /// <summary>
    /// Creates a new maintenance record.
    /// </summary>
    /// <param name="maintenance">
    /// Maintenance record to create.
    /// </param>
    /// <returns>
    /// Created maintenance record.
    /// </returns>
    Task<MaintenanceRecord> CreateAsync(
        MaintenanceRecord maintenance);

    /// <summary>
    /// Retrieves all maintenance records.
    /// </summary>
    /// <returns>
    /// Collection of maintenance records.
    /// </returns>
    Task<IEnumerable<MaintenanceDto>> GetAllAsync();

    /// <summary>
    /// Retrieves a maintenance record by identifier.
    /// </summary>
    /// <param name="id">
    /// Maintenance record identifier.
    /// </param>
    /// <returns>
    /// Maintenance record if found; otherwise null.
    /// </returns>
    Task<MaintenanceDto?> GetByIdAsync(int id);

    /// <summary>
    /// Deletes a maintenance record.
    /// </summary>
    /// <param name="id">
    /// Maintenance record identifier.
    /// </param>
    /// <returns>
    /// True if deleted successfully; otherwise false.
    /// </returns>
    Task<bool> DeleteAsync(int id);

    /// <summary>
    /// Updates an existing maintenance record.
    /// </summary>
    /// <param name="id">
    /// Maintenance record identifier.
    /// </param>
    /// <param name="dto">
    /// Updated maintenance information.
    /// </param>
    /// <returns>
    /// Updated maintenance record if found; otherwise null.
    /// </returns>
    Task<MaintenanceRecord?> UpdateAsync(
        int id,
        UpdateMaintenanceDto dto);
}