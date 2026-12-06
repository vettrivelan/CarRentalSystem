using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using CarRentalSystem.Core.DTOs;
using Xunit;

namespace CarRentalSystem.Tests.Integration;

/// <summary>
/// Integration tests for booking endpoints.
/// </summary>

public class BookingIntegrationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes a new instance of the
    /// BookingIntegrationTests class.
    /// </summary>
    /// <param name="factory">
    /// Custom web application factory.
    /// </param>

    public BookingIntegrationTests(
        CustomWebApplicationFactory factory)    
    {
        _httpClient = factory.CreateClient();
    }

    /// <summary>
    /// Verifies that a customer can create
    /// a booking successfully.
    /// </summary>

    [Fact]
    public async Task CreateBooking_ShouldReturnCreated()
    {
        await _httpClient.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                FirstName = "Booking",
                LastName = "User",
                Email = "booking@test.com",
                Password = "Password@123",
                PhoneNumber = "9876543210",
                Role = "Customer"
            });

        HttpResponseMessage loginResponse =
            await _httpClient.PostAsJsonAsync(
                "/api/auth/login",
                new
                {
                    Email = "booking@test.com",
                    Password = "Password@123"
                });

        LoginResponseDto? loginResult =
            await loginResponse.Content
                .ReadFromJsonAsync<LoginResponseDto>();

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                loginResult!.Token);

        BookingDto booking =
            new BookingDto
            {
                CarId = 1,
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(3)
            };

        HttpResponseMessage response =
            await _httpClient.PostAsJsonAsync(
                "/api/bookings",
                booking);

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);
    }

    /// <summary>
    /// Verifies that booking creation fails
    /// when the return date is before the start date.
    /// </summary>

    [Fact]
    public async Task CreateBooking_WithInvalidDates_ShouldReturnBadRequest()
    {
        await _httpClient.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                FirstName = "Invalid",
                LastName = "Date",
                Email = "invaliddate@test.com",
                Password = "Password@123",
                PhoneNumber = "9876543210",
                Role = "Customer"
            });

        HttpResponseMessage loginResponse =
            await _httpClient.PostAsJsonAsync(
                "/api/auth/login",
                new
                {
                    Email = "invaliddate@test.com",
                    Password = "Password@123"
                });

        LoginResponseDto? loginResult = 
            await loginResponse.Content
                .ReadFromJsonAsync<LoginResponseDto>();

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                loginResult!.Token);

        BookingDto booking =
            new BookingDto
            {
                CarId = 1,
                StartDate = DateTime.UtcNow.AddDays(5),
                EndDate = DateTime.UtcNow.AddDays(1)
            };

        HttpResponseMessage response =
            await _httpClient.PostAsJsonAsync(
                "/api/bookings",
                booking);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    /// <summary>
    /// Verifies that creating a booking with
    /// overlapping dates returns a conflict response.
    /// </summary>

    [Fact]
    public async Task CreateBooking_WithOverlappingDates_ShouldReturnConflict()
    {
        string email =
            $"{Guid.NewGuid()}@test.com";

        await _httpClient.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                FirstName = "Overlap",
                LastName = "User",
                Email = email,
                Password = "Password@123",
                PhoneNumber = "9876543210",
                Role = "Customer"
            });

        HttpResponseMessage loginResponse =
            await _httpClient.PostAsJsonAsync(
                "/api/auth/login",
                new
                {
                    Email = email,
                    Password = "Password@123"
                });

        string loginBody =
            await loginResponse.Content
                .ReadAsStringAsync();

        Console.WriteLine(
            $"Login Status = {loginResponse.StatusCode}");

        Console.WriteLine(
            $"Login Body = {loginBody}");

        LoginResponseDto? loginResult =
    await loginResponse.Content
        .ReadFromJsonAsync<LoginResponseDto>();

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                loginResult!.Token);

        int offset =
            Random.Shared.Next(100, 1000);

        BookingDto firstBooking =
            new BookingDto
            {
                CarId = 1,
                StartDate = DateTime.UtcNow.AddDays(offset),
                EndDate = DateTime.UtcNow.AddDays(offset + 3)
            };

        HttpResponseMessage firstResponse =
            await _httpClient.PostAsJsonAsync(
                "/api/bookings",
                firstBooking);

        Assert.Equal(
            HttpStatusCode.Created,
            firstResponse.StatusCode);

        BookingDto overlappingBooking =
            new BookingDto
            {
                CarId = 1,
                StartDate = DateTime.UtcNow.AddDays(offset + 1),
                EndDate = DateTime.UtcNow.AddDays(offset + 4)
            };

        HttpResponseMessage secondResponse =
            await _httpClient.PostAsJsonAsync(
                "/api/bookings",
                overlappingBooking);

        Assert.Equal(
            HttpStatusCode.Conflict,
            secondResponse.StatusCode);
    }

    /// <summary>
    /// Verifies that booking creation without
    /// authentication returns an unauthorized response.
    /// </summary>

    [Fact]
    public async Task CreateBooking_WithoutToken_ShouldReturnUnauthorized()
    {
        _httpClient.DefaultRequestHeaders.Authorization = null;

        BookingDto booking =
            new BookingDto
            {
                CarId = 1,
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(3)
            };

        HttpResponseMessage response =
            await _httpClient.PostAsJsonAsync(
                "/api/bookings",
                booking);

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }
}