using CarRentalSystem.Core.Constants;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Interfaces;
using CarRentalSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.Infrastructure.Repositories;

/// <summary>
/// Provides database operations for maintenance records.
/// </summary>
public class MaintenanceRepository : IMaintenanceRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the MaintenanceRepository.
    /// </summary>
    /// <param name="context">
    /// Database context.
    /// </param>
    public MaintenanceRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Creates a new maintenance record.
    /// </summary>
    public async Task<MaintenanceRecord> CreateAsync(
    MaintenanceRecord maintenance)
    {
        maintenance.CreatedBy =
            AuditConstants.SystemAdmin;
        maintenance.CreatedDate = DateTime.UtcNow;

        _context.MaintenanceRecords.Add(maintenance);

        await _context.SaveChangesAsync();

        return maintenance;
    }

    /// <summary>
    /// Retrieves all maintenance records.
    /// </summary>

    public async Task<IEnumerable<MaintenanceDto>> GetAllAsync()
    {
        return await _context.MaintenanceRecords
            .AsNoTracking()
            .Select(m => new MaintenanceDto
    {
                Id = m.Id,
                CarId = m.CarId,
                ServiceType = m.ServiceType,
                Description = m.Description,
                ServiceProvider = m.ServiceProvider,
                ServiceDate = m.ServiceDate,
                Cost = m.Cost,
                NextServiceDate = m.NextServiceDate,
                CreatedAt = m.CreatedDate
            })
            .ToListAsync();
    }

    /// <summary>
    /// Retrieves a maintenance record by identifier.
    /// </summary>

    public async Task<MaintenanceDto?> GetByIdAsync(int id)
    {
        return await _context.MaintenanceRecords
            .AsNoTracking()
            .Where(m => m.Id == id)
            .Select(m => new MaintenanceDto
            {
                Id = m.Id,
                CarId = m.CarId,
                ServiceType = m.ServiceType,
                Description = m.Description,
                ServiceProvider = m.ServiceProvider,
                ServiceDate = m.ServiceDate,
                Cost = m.Cost,
                NextServiceDate = m.NextServiceDate,
                CreatedAt = m.CreatedDate
            })
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// Updates an existing maintenance record.
    /// </summary>
    public async Task<MaintenanceRecord?> UpdateAsync(
        int id,
        UpdateMaintenanceDto dto)
    {
        MaintenanceRecord? maintenance =
            await _context.MaintenanceRecords.FindAsync(id);

        if (maintenance == null)
        {
            return null;
        }


        maintenance.ServiceType = dto.ServiceType;
        maintenance.Description = dto.Description;
        maintenance.ServiceProvider = dto.ServiceProvider;
        maintenance.ServiceDate = dto.ServiceDate!.Value;
        maintenance.Cost = dto.Cost;
        maintenance.NextServiceDate = dto.NextServiceDate;

        maintenance.UpdatedDate = DateTime.UtcNow;
        maintenance.UpdatedBy =
            AuditConstants.SystemAdmin;

        await _context.SaveChangesAsync();

        return maintenance;
    }

    /// <summary>
    /// Deletes a maintenance record.
    /// </summary>

    public async Task<bool> DeleteAsync(int id)
    {
        MaintenanceRecord? maintenance =
            await _context.MaintenanceRecords
                .FirstOrDefaultAsync(x => x.Id == id);

        if (maintenance == null)
        {
            return false;
        }

        _context.MaintenanceRecords.Remove(maintenance);

        await _context.SaveChangesAsync();

        return true;
    }
}