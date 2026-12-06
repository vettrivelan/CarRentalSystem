using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using CarRentalSystem.Core.DTOs;
using Xunit;

namespace CarRentalSystem.Tests.Integration;

/// <summary>
/// Integration tests for booking administration operations.
/// </summary>

public class BookingAdminIntegrationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes a new instance of the
    /// BookingAdminIntegrationTests class.
    /// </summary>
    /// <param name="factory">
    /// Custom web application factory.
    /// </param>

    public BookingAdminIntegrationTests(
        CustomWebApplicationFactory factory)
    {
        _httpClient = factory.CreateClient();
    }

    /// <summary>
    /// Verifies that an admin can approve
    /// a pending booking successfully.
    /// </summary>

    [Fact]
    public async Task ApproveBooking_ShouldReturnOk()
    {
        string email =
            Guid.NewGuid() + "@test.com";

        HttpResponseMessage registerResponse =
            await _httpClient.PostAsJsonAsync(
                "/api/auth/register",
                new
                {
                    FirstName = "Customer",
                    LastName = "User",
                    Email = email,
                    Password = "Password@123",
                    PhoneNumber = "9876543210"
                });

        string registerBody =
            await registerResponse.Content
                .ReadAsStringAsync();

        Console.WriteLine(
            $"Register Status: {registerResponse.StatusCode}");

        Console.WriteLine(
            $"Register Response: {registerBody}");

        Assert.Equal(
            HttpStatusCode.Created,
            registerResponse.StatusCode);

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
            $"Login Status: {loginResponse.StatusCode}");

        Console.WriteLine(
            $"Login Response: {loginBody}");

        LoginResponseDto? loginResult =
            System.Text.Json.JsonSerializer
                .Deserialize<LoginResponseDto>(
                    loginBody,
                    new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

        Console.WriteLine(
            $"Token: {loginResult?.Token}");

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                loginResult?.Token);

        int offset =
            Random.Shared.Next(100, 1000);

        BookingDto booking =
            new BookingDto
            {
                CarId = 1,
                StartDate = DateTime.UtcNow.AddDays(offset),
                EndDate = DateTime.UtcNow.AddDays(offset + 2)
            };

        HttpResponseMessage bookingResponse =
            await _httpClient.PostAsJsonAsync(
                "/api/bookings",
                booking);

        Assert.Equal(
            HttpStatusCode.Created,
            bookingResponse.StatusCode);

        BookingResponseDto? createdBooking =
            await bookingResponse.Content
                .ReadFromJsonAsync<BookingResponseDto>();

        await LoginAsAdmin();

        HttpResponseMessage approveResponse =
            await _httpClient.PutAsync(
                $"/api/bookings/{createdBooking!.Id}/approve",
                null);

        Assert.Equal(
            HttpStatusCode.OK,
            approveResponse.StatusCode);

        

    }

    /// <summary>
    /// Verifies that an approved booking
    /// can start the rental process.
    /// </summary>

    [Fact]
    public async Task StartRental_ShouldReturnOk()
    {
        int bookingId =
            await CreateApprovedBooking();

        HttpResponseMessage response =
            await _httpClient.PutAsync(
                $"/api/bookings/{bookingId}/start-rental",
                null);

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    /// <summary>
    /// Verifies that an active rental
    /// can be returned successfully.
    /// </summary>

    [Fact]
    public async Task ReturnCar_ShouldReturnOk()
    {
        int bookingId =
            await CreateApprovedBooking();

        await _httpClient.PutAsync(
            $"/api/bookings/{bookingId}/start-rental",
            null);

        HttpResponseMessage response =
            await _httpClient.PutAsync(
                $"/api/bookings/{bookingId}/return-car",
                null);

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    /// <summary>
    /// Verifies that an admin can reject
    /// a pending booking successfully.
    /// </summary>

    [Fact]
    public async Task RejectBooking_ShouldReturnOk()
    {
        int bookingId =
            await CreatePendingBooking();

        await LoginAsAdmin();

        HttpResponseMessage response =
            await _httpClient.PutAsync(
                $"/api/bookings/{bookingId}/reject",
                null);

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    /// <summary>
    /// Logs in using the seeded admin account.
    /// </summary>

    private async Task LoginAsAdmin()
    {
        HttpResponseMessage loginResponse =
            await _httpClient.PostAsJsonAsync(
                "/api/auth/login",
                new
                {
                    Email = "admin@test.com",
                    Password = "Password@123"
                });

        LoginResponseDto? login =
            await loginResponse.Content
                .ReadFromJsonAsync<LoginResponseDto>();

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                login!.Token);
    }

    /// <summary>
    /// Creates a pending booking and returns
    /// the generated booking identifier.
    /// </summary>

    private async Task<int> CreatePendingBooking()
    {
        string email =
            Guid.NewGuid() + "@test.com";

        await _httpClient.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                FirstName = "Customer",
                LastName = "User",
                Email = email,
                Password = "Password@123",
                PhoneNumber = "9876543210"
            });

        HttpResponseMessage loginResponse =
            await _httpClient.PostAsJsonAsync(
                "/api/auth/login",
                new
                {
                    Email = email,
                    Password = "Password@123"
                });

        LoginResponseDto? login =
            await loginResponse.Content
                .ReadFromJsonAsync<LoginResponseDto>();

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                login!.Token);

        int offset =
            Random.Shared.Next(10, 1000);

        BookingDto booking =
            new BookingDto
            {
                CarId = 1,
                StartDate = DateTime.UtcNow.AddDays(offset),
                EndDate = DateTime.UtcNow.AddDays(offset + 2)
            };

        HttpResponseMessage bookingResponse =
            await _httpClient.PostAsJsonAsync(
                "/api/bookings",
                booking);

        Assert.Equal(
           HttpStatusCode.Created,
           bookingResponse.StatusCode);

        BookingResponseDto? createdBooking =
            await bookingResponse.Content
                .ReadFromJsonAsync<BookingResponseDto>();

        return createdBooking!.Id;
    }

    /// <summary>
    /// Creates and approves a booking,
    /// then returns the booking identifier.
    /// </summary>

    private async Task<int> CreateApprovedBooking()
    {
        int bookingId =
            await CreatePendingBooking();

        await LoginAsAdmin();

        await _httpClient.PutAsync(
            $"/api/bookings/{bookingId}/approve",
            null);

        return bookingId;
    }
}