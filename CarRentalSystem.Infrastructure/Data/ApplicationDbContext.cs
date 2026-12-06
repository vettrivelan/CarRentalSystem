using CarRentalSystem.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<UserSecret> UserSecrets => Set<UserSecret>();
    public DbSet<PasswordResetOtp> PasswordResetOtps { get; set; }
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Feedback> Feedbacks => Set<Feedback>();
    public DbSet<MaintenanceRecord> MaintenanceRecords => Set<MaintenanceRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("vettri");

        // =========================
        // UNIQUE CONSTRAINTS
        // =========================

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Car>()
            .HasIndex(c => c.RegistrationNumber)
            .IsUnique();

        modelBuilder.Entity<Booking>()
            .HasIndex(b => b.BookingReferenceNumber)
            .IsUnique();

        modelBuilder.Entity<Payment>()
            .HasIndex(p => p.BookingId)
            .IsUnique();

        modelBuilder.Entity<Payment>()
            .HasIndex(p => p.TransactionId)
            .IsUnique();

        // =========================
        // BOOKING -> USER
        // =========================

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.User)
            .WithMany(u => u.Bookings)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // =========================
        // BOOKING -> CAR
        // =========================

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Car)
            .WithMany(c => c.Bookings)
            .HasForeignKey(b => b.CarId)
            .OnDelete(DeleteBehavior.Cascade);

        // =========================
        // PAYMENT -> BOOKING (1:1)
        // =========================

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.Booking)
            .WithOne(b => b.Payment)
            .HasForeignKey<Payment>(p => p.BookingId)
            .OnDelete(DeleteBehavior.Cascade);

        // =========================
        // FEEDBACK -> USER
        // =========================

        modelBuilder.Entity<Feedback>()
            .HasOne(f => f.User)
            .WithMany(u => u.Feedbacks)
            .HasForeignKey(f => f.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // =========================
        // FEEDBACK -> BOOKING
        // =========================

        modelBuilder.Entity<Feedback>()
            .HasOne(f => f.Booking)
            .WithMany()
            .HasForeignKey(f => f.BookingId)
            .OnDelete(DeleteBehavior.Cascade);

        // =========================
        // FEEDBACK -> CAR
        // =========================

        modelBuilder.Entity<Feedback>()
            .HasOne(f => f.Car)
            .WithMany()
            .HasForeignKey(f => f.CarId)
            .OnDelete(DeleteBehavior.Cascade);

        // =========================
        // MAINTENANCE -> CAR
        // =========================

        modelBuilder.Entity<MaintenanceRecord>()
            .HasOne(m => m.Car)
            .WithMany(c => c.MaintenanceRecords)
            .HasForeignKey(m => m.CarId)
            .OnDelete(DeleteBehavior.Cascade);

        // =========================
        // USERSECRET -> USER (1:1)
        // =========================

        modelBuilder.Entity<UserSecret>()
            .HasOne(us => us.User)
            .WithOne(u => u.UserSecret)
            .HasForeignKey<UserSecret>(us => us.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}