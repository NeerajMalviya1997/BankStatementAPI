using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace BankStatementAPI.Tests.IntegrationTests
{
    public class StatementsControllerIntegrationTests
        : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public StatementsControllerIntegrationTests(
            WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetStatement_ShouldReturn200_WhenTokenIsValid()
        {
            // Arrange
            var loginRequest = new
            {
                Username = "admin",
                Password = "password"
            };

            // Login API
            var loginResponse =
                await _client.PostAsJsonAsync(
                    "/api/v1/auth/login",
                    loginRequest);

            loginResponse.StatusCode
                .Should()
                .Be(HttpStatusCode.OK);

            var loginResult =
                await loginResponse.Content
                .ReadFromJsonAsync<TokenResponse>();

            loginResult.Should().NotBeNull();

            // Add JWT token
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    loginResult!.Token);

            // Test accountId
            var accountId =
                "11111111-1111-1111-1111-111111111111";

            // Call statement API
            var response =
                await _client.GetAsync(
                    $"/api/v1/statements/{accountId}" +
                    "?from=2026-05-01" +
                    "&to=2026-05-31" +
                    "&page=1" +
                    "&pageSize=10");

            // Assert
            response.StatusCode
                .Should()
                .Be(HttpStatusCode.OK);
        }
    }

    public class TokenResponse
    {
        public string Token
        {
            get;
            set;
        } = string.Empty;
    }
}