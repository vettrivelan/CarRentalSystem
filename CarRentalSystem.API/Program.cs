using CarRentalSystem.API.Mapping;
using CarRentalSystem.API.Middleware;
using CarRentalSystem.API.Services;
using CarRentalSystem.API.Services.Auth;
using CarRentalSystem.API.Services.Bookings;
using CarRentalSystem.API.Services.Cars;
using CarRentalSystem.API.Services.Feedbacks;
using CarRentalSystem.API.Services.FileStorage;
using CarRentalSystem.API.Services.Maintenance;
using CarRentalSystem.API.Services.Users;
using CarRentalSystem.Core.Interfaces;
using CarRentalSystem.Infrastructure.Data;
using CarRentalSystem.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;


namespace CarRentalSystem.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Database
            if (!builder.Environment.IsEnvironment("Testing"))
            {
                builder.Services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseNpgsql(
                        builder.Configuration.GetConnectionString("DefaultConnection"),
                        x => x.MigrationsHistoryTable("__EFMigrationsHistory", "vettri")));
            }

            // Add services
            builder.Services
                .AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.PropertyNamingPolicy =
                        JsonNamingPolicy.CamelCase;
                });

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddScoped<IJwtService, JwtService>();
            builder.Services.AddSwaggerGen();

            builder.Services.AddScoped<
                 IBookingService,
                 BookingService>();

            builder.Services.AddScoped<
                IFileStorageService,
                FileStorageService>();

            builder.Services.AddScoped<
                IPaymentService,
                PaymentService>();

            builder.Services.AddScoped<
                IReportService,
                ReportService>();

            builder.Services.AddScoped<
                IMaintenanceService,
                MaintenanceService>();

            builder.Services.AddScoped<
                IFeedbackService,
                FeedbackService>();

            builder.Services.AddScoped<
                IUserService,
                UserService>();

            builder.Services.AddScoped<
                ICarService,
                CarService>();

            builder.Services.AddAutoMapper(
                typeof(MappingProfile));

            var jwtKey =
                builder.Configuration["Jwt:Key"];


            builder.Services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters =
                        new TokenValidationParameters
                        {
                            ValidateIssuer = true,
                            ValidateAudience = true,
                            ValidateLifetime = true,
                            ValidateIssuerSigningKey = true,

                            ValidIssuer = builder.Configuration["Jwt:Issuer"],
                            ValidAudience = builder.Configuration["Jwt:Audience"],

                            IssuerSigningKey =
                                new SymmetricSecurityKey(
                                    Encoding.UTF8.GetBytes(jwtKey!))
                        };
                });

            builder.Services.AddAuthorization();
            builder.Services.AddScoped<ICarRepository, CarRepository>();
            builder.Services.AddScoped<IBookingRepository, BookingRepository>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            
            builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
            builder.Services.AddScoped<IFeedbackRepository, FeedbackRepository>();
            builder.Services.AddScoped<IReportRepository, ReportRepository>();
            builder.Services.AddScoped<IMaintenanceRepository, MaintenanceRepository>();
            builder.Services.AddScoped<IPasswordResetOtpRepository,PasswordResetOtpRepository>();

            builder.Services.AddScoped<IRepositoryWrapper, RepositoryWrapper>();


            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();

                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseMiddleware<ExceptionMiddleware>();

            app.UseStaticFiles();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}