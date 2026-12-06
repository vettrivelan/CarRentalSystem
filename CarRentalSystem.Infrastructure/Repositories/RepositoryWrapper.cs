using CarRentalSystem.Core.Interfaces;

public class RepositoryWrapper : IRepositoryWrapper
{
    public IBookingRepository Bookings { get; }

    public ICarRepository Cars { get; }

    public IUserRepository Users { get; }

    public IPaymentRepository Payments { get; }

    public IMaintenanceRepository Maintenances { get; }

    public IFeedbackRepository Feedbacks { get; }

    public IReportRepository Reports { get; }

    public IPasswordResetOtpRepository OtpRepository { get; }

    public RepositoryWrapper(
        IBookingRepository bookings,
        ICarRepository cars,
        IUserRepository users,
        IPaymentRepository payments,
        IMaintenanceRepository maintenances,
        IFeedbackRepository feedbacks,
        IReportRepository reports,
        IPasswordResetOtpRepository otpRepository)
    {
        Bookings = bookings;
        Cars = cars;
        Users = users;
        Payments = payments;
        Maintenances = maintenances;
        Feedbacks = feedbacks;
        Reports = reports;
        OtpRepository = otpRepository;

    }
}