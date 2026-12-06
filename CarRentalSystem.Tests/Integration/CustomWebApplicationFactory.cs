using CarRentalSystem.API;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace CarRentalSystem.Tests.Integration;

/// <summary>
/// Custom web application factory used for
/// integration testing with an in-memory database.
/// </summary>

public class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{

    /// <summary>
    /// Configures the test host and replaces the
    /// production database with an in-memory database.
    /// Seeds required test data.
    /// </summary>
    /// <param name="builder">
    /// Web host builder.
    /// </param>
    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            ServiceDescriptor? descriptor =
                services.SingleOrDefault(
                    d => d.ServiceType ==
                    typeof(DbContextOptions<ApplicationDbContext>));

            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<ApplicationDbContext>(
                options =>
                {
                    options.UseInMemoryDatabase(
                        "IntegrationTestDb");
                });

            ServiceProvider serviceProvider =
    services.BuildServiceProvider();

            using IServiceScope scope =
                serviceProvider.CreateScope();

            ApplicationDbContext dbContext =
                scope.ServiceProvider
                    .GetRequiredService<ApplicationDbContext>();

            dbContext.Database.EnsureCreated();

            if (!dbContext.Cars.Any())
            {
                dbContext.Cars.Add(
                    new Car
                    {
                        Make = "Toyota",
                        Model = "Corolla",
                        Year = 2024,
                        FuelType = "Petrol",
                        TransmissionType = "Automatic",
                        SeatingCapacity = 5,
                        RegistrationNumber = "TN01TEST",
                        CarType = "Sedan",
                        RentalPricePerDay = 1000,
                        IsAvailable = true,
                        CurrentLocation = "Chennai",
                        VehicleImageUrl = "test.jpg"
                    });

                dbContext.SaveChanges();
            }

            if (!dbContext.Users.Any(u => u.Email == "admin@test.com"))
            {
                string salt = Guid.NewGuid().ToString();

                string hash =
                    Convert.ToBase64String(
                        SHA256.HashData(
                            Encoding.UTF8.GetBytes(
                                "Password@123" + salt)));

                User admin =
                    new User
                    {
                        FirstName = "Admin",
                        LastName = "User",
                        Email = "admin@test.com",
                        Role = "Admin",
                        PhoneNumber = "9999999999",
                        DrivingLicenseNumber = "ADMIN123"
                    };

                dbContext.Users.Add(admin);
                dbContext.SaveChanges();

                dbContext.UserSecrets.Add(
                    new UserSecret
                    {
                        UserId = admin.Id,
                        PasswordHash = hash,
                        PasswordSalt = salt,
                        FailedLoginAttempts = 0
                    });

                dbContext.SaveChanges();
            }
        });
    }
}