using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using CarRentalSystem.Core.DTOs;
using Xunit;

namespace CarRentalSystem.Tests.Integration;

/// <summary>
/// Integration tests for user management endpoints.
/// </summary>

public class UsersIntegrationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes a new instance of the
    /// UsersIntegrationTests class.
    /// </summary>
    /// <param name="factory">
    /// Custom web application factory.
    /// </param>

    public UsersIntegrationTests(
        CustomWebApplicationFactory factory)
    {
        _httpClient = factory.CreateClient();
    }

    /// <summary>
    /// Verifies that an admin can retrieve
    /// all users successfully.
    /// </summary>

    [Fact]
    public async Task GetUsers_ShouldReturnOk()
    {
        await LoginAsAdmin();

        HttpResponseMessage response =
            await _httpClient.GetAsync(
                "/api/users");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    /// <summary>
    /// Verifies that an admin can retrieve
    /// a user by identifier successfully.
    /// </summary>

    [Fact]
    public async Task GetUserById_ShouldReturnOk()
    {
        await LoginAsAdmin();

        HttpResponseMessage response =
            await _httpClient.GetAsync(
                "/api/users/1");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    /// <summary>
    /// Verifies that a user can retrieve
    /// their profile successfully.
    /// </summary>

    [Fact]
    public async Task GetProfile_ShouldReturnOk()
    {
        string email =
            Guid.NewGuid() + "@test.com";

        await RegisterAndLoginUser(email);

        HttpResponseMessage response =
            await _httpClient.GetAsync(
                "/api/users/profile");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    /// <summary>
    /// Verifies that a user can update
    /// their profile successfully.
    /// </summary>

    [Fact]
    public async Task UpdateUser_ShouldReturnOk()
    {
        string email =
            Guid.NewGuid() + "@test.com";

        int userId =
            await RegisterAndLoginUser(email);

        UpdateUserDto dto =
            new UpdateUserDto
            {
                FirstName = "Updated",
                LastName = "User",
                PhoneNumber = "9876543210",
                AddressLine1 = "123 Main Street",
                AddressLine2 = "Near Bus Stand",
                City = "Chennai",
                State = "Tamil Nadu",
                PostalCode = "600001",
                Country = "India"
            };

        HttpResponseMessage response =
            await _httpClient.PutAsJsonAsync(
                $"/api/users/{userId}",
                dto);

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    /// <summary>
    /// Verifies that an admin can delete
    /// a user successfully.
    /// </summary>

    [Fact]
    public async Task DeleteUser_ShouldReturnOk()
    {
        string email =
            Guid.NewGuid() + "@test.com";

        int userId =
            await RegisterAndLoginUser(email);

        await LoginAsAdmin();

        HttpResponseMessage response =
            await _httpClient.DeleteAsync(
                $"/api/users/{userId}");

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
    /// Registers a user, logs in, and returns
    /// the generated user identifier.
    /// </summary>
    /// <param name="email">
    /// User email address.
    /// </param>
    /// <returns>
    /// Generated user identifier.
    /// </returns>

    private async Task<int> RegisterAndLoginUser(
        string email)
    {
        await _httpClient.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                FirstName = "Test",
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

        HttpResponseMessage profileResponse =
            await _httpClient.GetAsync(
                "/api/users/profile");

        UserProfileDto? profile =
            await profileResponse.Content
                .ReadFromJsonAsync<UserProfileDto>();

        return profile!.Id;
    }
}