using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Interfaces;
using CarRentalSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using CarRentalSystem.Core.DTOs.Reports;
using CarRentalSystem.Core.Constants;

namespace CarRentalSystem.Infrastructure.Repositories;

/// <summary>
/// Provides reporting related database operations.
/// </summary>
public class ReportRepository : IReportRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the ReportRepository.
    /// </summary>
    /// <param name="context">
    /// Database context.
    /// </param>
    public ReportRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves dashboard summary statistics.
    /// </summary>

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
    {
        return new DashboardSummaryDto
        {
            TotalUsers = await _context.Users
                .AsNoTracking()
                .CountAsync(),

            TotalCars = await _context.Cars
                .AsNoTracking()
                .CountAsync(),

            TotalBookings = await _context.Bookings
                .AsNoTracking()
                .CountAsync(),

            TotalRevenue = await _context.Payments
                .AsNoTracking()
                .SumAsync(p => p.Amount),

            AvailableCars = await _context.Cars
                .AsNoTracking()
                .CountAsync(c => c.IsAvailable),

            ActiveBookings = await _context.Bookings
                .AsNoTracking()
                .CountAsync(
                    b => b.BookingStatus ==
                         BookingStatusConstants.Pending),

            CompletedBookings = await _context.Bookings
                .AsNoTracking()
                .CountAsync(
                    b => b.BookingStatus ==
                         BookingStatusConstants.Completed),

            CancelledBookings = await _context.Bookings
                .AsNoTracking()
                .CountAsync(
                    b => b.BookingStatus ==
                         BookingStatusConstants.Rejected)
                };
    }

    /// <summary>
    /// Retrieves profitability details for all cars.
    /// </summary>

    public async Task<IEnumerable<CarProfitabilityDto>> GetCarProfitabilityAsync()
    {
        return await _context.Bookings
            .AsNoTracking()
            .GroupBy(b => new
            {
                b.CarId,
                b.Car.Make,
                b.Car.Model
            })
            .Select(g => new CarProfitabilityDto
            {
                CarId = g.Key.CarId,
                Make = g.Key.Make,
                Model = g.Key.Model,
                TotalBookings = g.Count(),
                TotalRevenue = g.Sum(x => x.TotalCost)
            })
            .OrderByDescending(x => x.TotalRevenue)
            .ToListAsync();
    }
}