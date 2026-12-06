using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using CarRentalSystem.Core.DTOs;
using Xunit;

namespace CarRentalSystem.Tests.Integration;

/// <summary>
/// Integration tests for car management endpoints.
/// </summary>

public class CarsIntegrationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes a new instance of the
    /// CarsIntegrationTests class.
    /// </summary>
    /// <param name="factory">
    /// Custom web application factory.
    /// </param>

    public CarsIntegrationTests(
        CustomWebApplicationFactory factory)
    {
        _httpClient = factory.CreateClient();
    }
    /// <summary>
    /// Verifies that all cars can be
    /// retrieved successfully.
    /// </summary>

    [Fact]
    public async Task GetCars_ShouldReturnOk()
    {
        HttpResponseMessage response =
            await _httpClient.GetAsync(
                "/api/cars");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    /// <summary>
    /// Verifies that a car can be retrieved
    /// successfully using its identifier.
    /// </summary>

    [Fact]
    public async Task GetCarById_ShouldReturnOk()
    {
        HttpResponseMessage response =
            await _httpClient.GetAsync(
                "/api/cars/1");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    /// <summary>
    /// Verifies that popular cars can be
    /// retrieved successfully.
    /// </summary>

    [Fact]
    public async Task GetPopularCars_ShouldReturnOk()
    {
        HttpResponseMessage response =
            await _httpClient.GetAsync(
                "/api/cars/popular");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    /// <summary>
    /// Verifies that an admin can create
    /// a new car successfully.
    /// </summary>

    [Fact]
    public async Task CreateCar_ShouldReturnCreated()
    {
        await LoginAsAdmin();

        CreateCarDto car =
            new CreateCarDto
            {
                Make = "Honda",
                Model = "City",
                Year = 2024,
                FuelType = "Petrol",
                TransmissionType = "Automatic",
                SeatingCapacity = 5,
                RegistrationNumber =
                    "TN" + Guid.NewGuid().ToString("N")[..6],
                CarType = "Sedan",
                RentalPricePerDay = 1500,
                IsAvailable = true,
                CurrentLocation = "Chennai",
                VehicleImageUrl = "test.jpg"
            };

        HttpResponseMessage response =
            await _httpClient.PostAsJsonAsync(
                "/api/cars",
                car);

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);
    }

    /// <summary>
    /// Verifies that an admin can update
    /// an existing car successfully.
    /// </summary>

    [Fact]
    public async Task UpdateCar_ShouldReturnOk()
    {
        await LoginAsAdmin();

        UpdateCarDto car =
            new UpdateCarDto
            {
                Make = "Toyota",
                Model = "Updated Corolla",
                Year = 2024,
                FuelType = "Petrol",
                TransmissionType = "Automatic",
                SeatingCapacity = 5,
                RegistrationNumber = "TN01UPDATE",
                CarType = "Sedan",
                RentalPricePerDay = 1800,
                IsAvailable = true,
                CurrentLocation = "Chennai",
                VehicleImageUrl = "updated.jpg"
            };

        HttpResponseMessage response =
            await _httpClient.PutAsJsonAsync(
                "/api/cars/1",
                car);

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    /// <summary>
    /// Verifies that an admin can delete
    /// an existing car successfully.
    /// </summary>

    [Fact]
    public async Task DeleteCar_ShouldReturnOk()
    {
        await LoginAsAdmin();

        CreateCarDto car =
            new CreateCarDto
            {
                Make = "Delete",
                Model = "Me",
                Year = 2024,
                FuelType = "Petrol",
                TransmissionType = "Automatic",
                SeatingCapacity = 5,
                RegistrationNumber =
                    "TN" + Guid.NewGuid().ToString("N")[..6],
                CarType = "Sedan",
                RentalPricePerDay = 1000,
                IsAvailable = true,
                CurrentLocation = "Chennai",
                VehicleImageUrl = "delete.jpg"
            };

        HttpResponseMessage createResponse =
            await _httpClient.PostAsJsonAsync(
                "/api/cars",
                car);

        CarCreatedResponseDto? createdCar =
            await createResponse.Content
                .ReadFromJsonAsync<CarCreatedResponseDto>();

        HttpResponseMessage response =
            await _httpClient.DeleteAsync(
                $"/api/cars/{createdCar!.Id}");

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


}