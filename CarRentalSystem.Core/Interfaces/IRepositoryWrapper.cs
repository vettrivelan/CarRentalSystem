using CarRentalSystem.Core.Interfaces;

public interface IRepositoryWrapper
{
    IBookingRepository Bookings { get; }
    ICarRepository Cars { get; }
    IUserRepository Users { get; }
    IPaymentRepository Payments { get; }
    IMaintenanceRepository Maintenances { get; }
    IFeedbackRepository Feedbacks { get; }
    IReportRepository Reports { get; }

    IPasswordResetOtpRepository OtpRepository { get; }
}