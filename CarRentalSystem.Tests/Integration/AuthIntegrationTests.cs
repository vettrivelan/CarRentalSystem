using Microsoft.AspNetCore.Identity.Data;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using Xunit;

namespace CarRentalSystem.Tests.Integration
{
    /// <summary>
    /// Integration tests for authentication endpoints.
    /// </summary>
    public class AuthIntegrationTests
    : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes a new instance of the AuthIntegrationTests class.
    /// </summary>
    /// <param name="factory">
    /// Custom web application factory.
    /// </param>
    public AuthIntegrationTests(
        CustomWebApplicationFactory factory)
        {
            _httpClient = factory.CreateClient();
        }

        /// <summary>
        /// Verifies that a user can be registered successfully.
        /// </summary>
        [Fact]
        public async Task RegisterUser_ShouldReturnCreatedStatusCode()
        {
            RegisterUserRequest request =
                new RegisterUserRequest
                {
                    FirstName = "Test",
                    LastName = "User",
                    Email = "testuser@test.com",
                    Password = "Password@123",
                    PhoneNumber = "9876543210",
                    Role = "Customer"
                };

            HttpResponseMessage response =
                await _httpClient.PostAsJsonAsync(
                    "/api/auth/register",
                    request);

            string responseBody =
                await response.Content.ReadAsStringAsync();

            Console.WriteLine(responseBody);

            Assert.True(
                response.IsSuccessStatusCode,
                responseBody);
        }

        /// <summary>
        /// Verifies that registering a user with an existing email
        /// returns a conflict response.
        /// </summary>

        [Fact]
        public async Task RegisterUser_WithDuplicateEmail_ShouldReturnConflict()
        {
            RegisterUserRequest request =
                new RegisterUserRequest
                {
                    FirstName = "Test",
                    LastName = "User",
                    Email = "duplicate@test.com",
                    Password = "Password@123",
                    PhoneNumber = "9876543210",
                    Role = "Customer"
                };

            await _httpClient.PostAsJsonAsync(
                "/api/auth/register",
                request);

            HttpResponseMessage response =
                await _httpClient.PostAsJsonAsync(
                    "/api/auth/register",
                    request);

            Assert.Equal(
                HttpStatusCode.Conflict,
                response.StatusCode);
        }

        /// <summary>
        /// Verifies that login succeeds when valid
        /// credentials are provided.
        /// </summary>

        [Fact]
        public async Task Login_WithValidCredentials_ShouldReturnOk()
        {
            RegisterUserRequest registerRequest =
                new RegisterUserRequest
                {
                    FirstName = "Login",
                    LastName = "User",
                    Email = "login@test.com",
                    Password = "Password@123",
                    PhoneNumber = "9876543210",
                    Role = "Customer"
                };

            await _httpClient.PostAsJsonAsync(
                "/api/auth/register",
                registerRequest);

            LoginRequest loginRequest =
                new LoginRequest
                {
                    Email = "login@test.com",
                    Password = "Password@123"
                };

            HttpResponseMessage response =
                await _httpClient.PostAsJsonAsync(
                    "/api/auth/login",
                    loginRequest);

            Assert.Equal(
                HttpStatusCode.OK,
                response.StatusCode);
        }

        /// <summary>
        /// Verifies that login fails when an
        /// incorrect password is provided.
        /// </summary>

        [Fact]
        public async Task Login_WithInvalidPassword_ShouldReturnUnauthorized()
        {
            RegisterUserRequest registerRequest =
                new RegisterUserRequest
                {
                    FirstName = "Login",
                    LastName = "User",
                    Email = "wrongpassword@test.com",
                    Password = "Password@123",
                    PhoneNumber = "9876543210",
                    Role = "Customer"
                };

            await _httpClient.PostAsJsonAsync(
                "/api/auth/register",
                registerRequest);

            LoginRequest loginRequest =
                new LoginRequest
                {
                    Email = "wrongpassword@test.com",
                    Password = "WrongPassword"
                };

            HttpResponseMessage response =
                await _httpClient.PostAsJsonAsync(
                    "/api/auth/login",
                    loginRequest);

            Assert.Equal(
                HttpStatusCode.Unauthorized,
                response.StatusCode);
        }

        /// <summary>
        /// Verifies that the seeded admin user
        /// can log in successfully.
        /// </summary>


        [Fact]
        public async Task AdminLogin_ShouldReturnOk()
        {
            HttpResponseMessage response =
                await _httpClient.PostAsJsonAsync(
                    "/api/auth/login",
                    new
                    {
                        Email = "admin@test.com",
                        Password = "Password@123"
                    });

            string responseBody =
                await response.Content.ReadAsStringAsync();

            Console.WriteLine(responseBody);

            Assert.Equal(
                HttpStatusCode.OK,
                response.StatusCode);
        }

        /// <summary>
        /// Request model used for user registration
        /// integration tests.
        /// </summary>
        private sealed class RegisterUserRequest
        {
            public string FirstName { get; set; } = string.Empty;

            public string LastName { get; set; } = string.Empty;

            public string Email { get; set; } = string.Empty;

            public string Password { get; set; } = string.Empty;

            public string PhoneNumber { get; set; } = string.Empty;

            public string Role { get; set; } = string.Empty;
        }
    }


}
