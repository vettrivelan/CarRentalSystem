using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using CarRentalSystem.Core.DTOs;
using Xunit;

namespace CarRentalSystem.Tests.Integration;

/// <summary>
/// Integration tests for payment endpoints.
/// </summary>

public class PaymentIntegrationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes a new instance of the
    /// PaymentIntegrationTests class.
    /// </summary>
    /// <param name="factory">
    /// Custom web application factory.
    /// </param>

    public PaymentIntegrationTests(
        CustomWebApplicationFactory factory)
    {
        _httpClient = factory.CreateClient();
    }

    /// <summary>
    /// Verifies that a customer can create
    /// a payment successfully for a booking.
    /// </summary>

    [Fact]
    public async Task CreatePayment_ShouldReturnCreated()
    {
        await _httpClient.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                FirstName = "Payment",
                LastName = "User",
                Email = "payment@test.com",
                Password = "Password@123",
                PhoneNumber = "9876543210",
                Role = "Customer"
            });

        HttpResponseMessage loginResponse =
            await _httpClient.PostAsJsonAsync(
                "/api/auth/login",
                new
                {
                    Email = "payment@test.com",
                    Password = "Password@123"
                });

        LoginResponseDto? loginResult =
            await loginResponse.Content
                .ReadFromJsonAsync<LoginResponseDto>();

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                loginResult!.Token);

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

        string bookingBody =
            await bookingResponse.Content
                .ReadAsStringAsync();

        Console.WriteLine(
            $"Booking Status: {bookingResponse.StatusCode}");

        Console.WriteLine(
            $"Booking Response: {bookingBody}");

        Assert.Equal(
            HttpStatusCode.Created,
            bookingResponse.StatusCode);

        BookingResponseDto? createdBooking =
            await bookingResponse.Content
                .ReadFromJsonAsync<BookingResponseDto>();

        CreatePaymentDto payment =
            new CreatePaymentDto
            {
                BookingId = createdBooking!.Id,
                Amount = createdBooking.TotalCost,
                PaymentMethod = "UPI"
            };

        HttpResponseMessage paymentResponse =
            await _httpClient.PostAsJsonAsync(
                "/api/payments",
                payment);

        string paymentBody =
            await paymentResponse.Content
                .ReadAsStringAsync();

        Console.WriteLine(
            $"Payment Status: {paymentResponse.StatusCode}");

        Console.WriteLine(
            $"Payment Response: {paymentBody}");

        Assert.Equal(
            HttpStatusCode.Created,
            paymentResponse.StatusCode);
    }

    /// <summary>
    /// Verifies that creating a payment for
    /// a non-existing booking returns not found.
    /// </summary>

    [Fact]
    public async Task CreatePayment_WithInvalidBooking_ShouldReturnNotFound()
    {
        await RegisterAndLoginCustomer();

        CreatePaymentDto payment =
            new CreatePaymentDto
            {
                BookingId = 99999,
                Amount = 1000,
                PaymentMethod = "UPI"
            };

        HttpResponseMessage response =
            await _httpClient.PostAsJsonAsync(
                "/api/payments",
                payment);

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }

    /// <summary>
    /// Verifies that duplicate payments for
    /// the same booking return a conflict response.
    /// </summary>

    [Fact]
    public async Task CreatePayment_DuplicatePayment_ShouldReturnConflict()
    {
        int bookingId =
            await CreateBookingAndLoginCustomer();

        CreatePaymentDto payment =
            new CreatePaymentDto
            {
                BookingId = bookingId,
                Amount = 5000,
                PaymentMethod = "UPI"
            };

        await _httpClient.PostAsJsonAsync(
            "/api/payments",
            payment);

        HttpResponseMessage secondResponse =
            await _httpClient.PostAsJsonAsync(
                "/api/payments",
                payment);

        Assert.Equal(
            HttpStatusCode.Conflict,
            secondResponse.StatusCode);
    }

    /// <summary>
    /// Verifies that creating a payment without
    /// authentication returns an unauthorized response.
    /// </summary>

    [Fact]
    public async Task CreatePayment_WithoutToken_ShouldReturnUnauthorized()
    {
        CreatePaymentDto payment =
            new CreatePaymentDto
            {
                BookingId = 1,
                Amount = 1000,
                PaymentMethod = "UPI"
            };

        HttpResponseMessage response =
            await _httpClient.PostAsJsonAsync(
                "/api/payments",
                payment);

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    /// <summary>
    /// Registers and logs in a customer user.
    /// </summary>

    private async Task RegisterAndLoginCustomer()
    {
        string email = Guid.NewGuid() + "@test.com";

        await _httpClient.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                FirstName = "Payment",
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

        LoginResponseDto? loginResult =
            await loginResponse.Content
                .ReadFromJsonAsync<LoginResponseDto>();

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                loginResult!.Token);
    }

    /// <summary>
    /// Creates a booking for a customer and
    /// returns the generated booking identifier.
    /// </summary>

    private async Task<int> CreateBookingAndLoginCustomer()
    {
        string email = Guid.NewGuid() + "@test.com";

        await _httpClient.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                FirstName = "Booking",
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

        LoginResponseDto? loginResult =
            await loginResponse.Content
                .ReadFromJsonAsync<LoginResponseDto>();

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                loginResult!.Token);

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

        BookingResponseDto? createdBooking =
            await bookingResponse.Content
                .ReadFromJsonAsync<BookingResponseDto>();

        return createdBooking!.Id;
    }
}