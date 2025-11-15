using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using movies_site_scraper.Models.DTOs;

namespace movies_site_scraper.Tests;

public class AuthenticationIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthenticationIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetToken_WithValidCredentials_ReturnsAccessToken()
    {
        // Arrange
        var request = new TokenRequest
        {
            GrantType = "client_credentials",
            ClientId = "SplitJobAssignment",
            ClientSecret = "kH1kyMSO32BZ1qkUS1TtaHJz4XnzPVQdN9KC0BinCCfRpaZCjW"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/token", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>();
        tokenResponse.Should().NotBeNull();
        tokenResponse!.AccessToken.Should().NotBeNullOrEmpty();
        tokenResponse.TokenType.Should().Be("Bearer");
        tokenResponse.ExpiresIn.Should().Be(3600);
    }

    [Fact]
    public async Task GetToken_WithInvalidClientId_ReturnsUnauthorized()
    {
        // Arrange
        var request = new TokenRequest
        {
            GrantType = "client_credentials",
            ClientId = "InvalidClient",
            ClientSecret = "kH1kyMSO32BZ1qkUS1TtaHJz4XnzPVQdN9KC0BinCCfRpaZCjW"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/token", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetToken_WithInvalidClientSecret_ReturnsUnauthorized()
    {
        // Arrange
        var request = new TokenRequest
        {
            GrantType = "client_credentials",
            ClientId = "SplitJobAssignment",
            ClientSecret = "WrongSecret"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/token", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetToken_WithInvalidGrantType_ReturnsUnauthorized()
    {
        // Arrange
        var request = new TokenRequest
        {
            GrantType = "password",
            ClientId = "SplitJobAssignment",
            ClientSecret = "kH1kyMSO32BZ1qkUS1TtaHJz4XnzPVQdN9KC0BinCCfRpaZCjW"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/token", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task AccessProtectedEndpoint_WithoutToken_ReturnsUnauthorized()
    {
        // Act
        var response = await _client.GetAsync("/api/actors");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task AccessProtectedEndpoint_WithValidToken_ReturnsSuccess()
    {
        // Arrange
        var token = await GetValidTokenAsync();
        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/actors");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private async Task<string> GetValidTokenAsync()
    {
        var request = new TokenRequest
        {
            GrantType = "client_credentials",
            ClientId = "SplitJobAssignment",
            ClientSecret = "kH1kyMSO32BZ1qkUS1TtaHJz4XnzPVQdN9KC0BinCCfRpaZCjW"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/token", request);
        var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>();
        return tokenResponse!.AccessToken;
    }
}

