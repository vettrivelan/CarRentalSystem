using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Interfaces;
using CarRentalSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.Infrastructure.Repositories;

public class PasswordResetOtpRepository : IPasswordResetOtpRepository
{
    private readonly ApplicationDbContext _context;

    public PasswordResetOtpRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(PasswordResetOtp otp)
    {
        await _context.PasswordResetOtps.AddAsync(otp);
    }

    public async Task<PasswordResetOtp?> GetLatestOtpAsync(int userId)
    {
        return await _context.PasswordResetOtps
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.Id)
            .FirstOrDefaultAsync();
    }

    public async Task<PasswordResetOtp?> GetByOtpAsync(
    int userId,
    string otpCode)
    {
        return await _context.PasswordResetOtps
            .FirstOrDefaultAsync(x =>
                x.UserId == userId &&
                x.OtpCode == otpCode &&
                !x.IsUsed);
    }
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}