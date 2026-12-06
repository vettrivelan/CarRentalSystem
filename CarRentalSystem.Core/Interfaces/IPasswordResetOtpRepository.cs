using CarRentalSystem.Core.Entities;

namespace CarRentalSystem.Core.Interfaces;

public interface IPasswordResetOtpRepository
{
    Task AddAsync(PasswordResetOtp otp);

    Task<PasswordResetOtp?> GetLatestOtpAsync(int userId);

    Task<PasswordResetOtp?> GetByOtpAsync(
    int userId,
    string otpCode);

    Task SaveChangesAsync();
}