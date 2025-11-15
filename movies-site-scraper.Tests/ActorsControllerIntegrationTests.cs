using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using movies_site_scraper.Models.DTOs;

namespace movies_site_scraper.Tests;

public class ActorsControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ActorsControllerIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<string> GetAuthTokenAsync()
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

    private void SetAuthorizationHeader(string token)
    {
        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    }

    [Fact]
    public async Task GetActors_WithValidToken_ReturnsPaginatedList()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        SetAuthorizationHeader(token);

        // Act
        var response = await _client.GetAsync("/api/actors?page=1&pageSize=5");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<ActorSummaryDto>>();
        result.Should().NotBeNull();
        result!.Data.Should().NotBeEmpty();
        result.Page.Should().Be(1);
        result.PageSize.Should().Be(5);
        result.TotalCount.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetActors_WithoutToken_ReturnsUnauthorized()
    {
        // Act
        var response = await _client.GetAsync("/api/actors");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetActorById_WithValidId_ReturnsActorDetails()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        SetAuthorizationHeader(token);

        // Act
        var response = await _client.GetAsync("/api/actors/1");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var actor = await response.Content.ReadFromJsonAsync<ActorDto>();
        actor.Should().NotBeNull();
        actor!.Id.Should().Be(1);
        actor.Name.Should().NotBeNullOrEmpty();
        actor.Rank.Should().BeGreaterThan(0);
        actor.Source.Should().Be("IMDb");
    }

    [Fact]
    public async Task GetActorById_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        SetAuthorizationHeader(token);

        // Act
        var response = await _client.GetAsync("/api/actors/99999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateActor_WithValidData_ReturnsCreatedActor()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        SetAuthorizationHeader(token);

        var newActor = new CreateActorDto
        {
            Name = "Test Actor",
            Rank = 9999,
            ImageUrl = "https://example.com/test.jpg",
            ProfileUrl = "https://www.imdb.com/name/test/",
            KnownFor = new List<string> { "Test Movie 1", "Test Movie 2" },
            Bio = "This is a test actor created by xUnit tests"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/actors", newActor);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdActor = await response.Content.ReadFromJsonAsync<ActorDto>();
        createdActor.Should().NotBeNull();
        createdActor!.Name.Should().Be(newActor.Name);
        createdActor.Rank.Should().Be(newActor.Rank);
        createdActor.Bio.Should().Be(newActor.Bio);

        // Verify Location header
        response.Headers.Location.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateActor_WithMissingRequiredFields_ReturnsBadRequest()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        SetAuthorizationHeader(token);

        var invalidActor = new CreateActorDto
        {
            Name = "", // Invalid: empty name
            Rank = 0,  // Invalid: rank must be > 0
            ImageUrl = "not-a-url", // Invalid: not a valid URL
            ProfileUrl = "https://www.imdb.com/name/test/",
            KnownFor = new List<string>(),
            Bio = ""
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/actors", invalidActor);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateActor_WithValidData_ReturnsUpdatedActor()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        SetAuthorizationHeader(token);

        // First, create an actor
        var newActor = new CreateActorDto
        {
            Name = "Actor To Update",
            Rank = 8888,
            ImageUrl = "https://example.com/update.jpg",
            ProfileUrl = "https://www.imdb.com/name/update/",
            KnownFor = new List<string> { "Movie 1" },
            Bio = "Original bio"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/actors", newActor);
        var createdActor = await createResponse.Content.ReadFromJsonAsync<ActorDto>();

        // Now update it
        var updateData = new UpdateActorDto
        {
            Name = "Actor To Update - UPDATED",
            Bio = "Updated biography"
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/actors/{createdActor!.Id}", updateData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var updatedActor = await response.Content.ReadFromJsonAsync<ActorDto>();
        updatedActor.Should().NotBeNull();
        updatedActor!.Name.Should().Be(updateData.Name);
        updatedActor.Bio.Should().Be(updateData.Bio);
        updatedActor.Rank.Should().Be(newActor.Rank); // Unchanged fields should remain
    }

    [Fact]
    public async Task UpdateActor_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        SetAuthorizationHeader(token);

        var updateData = new UpdateActorDto
        {
            Name = "Updated Name"
        };

        // Act
        var response = await _client.PutAsJsonAsync("/api/actors/99999", updateData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteActor_WithValidId_ReturnsNoContent()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        SetAuthorizationHeader(token);

        // First, create an actor
        var newActor = new CreateActorDto
        {
            Name = "Actor To Delete",
            Rank = 7777,
            ImageUrl = "https://example.com/delete.jpg",
            ProfileUrl = "https://www.imdb.com/name/delete/",
            KnownFor = new List<string> { "Movie 1" },
            Bio = "Will be deleted"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/actors", newActor);
        var createdActor = await createResponse.Content.ReadFromJsonAsync<ActorDto>();

        // Act
        var response = await _client.DeleteAsync($"/api/actors/{createdActor!.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verify it's actually deleted
        var getResponse = await _client.GetAsync($"/api/actors/{createdActor.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteActor_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        SetAuthorizationHeader(token);

        // Act
        var response = await _client.DeleteAsync("/api/actors/99999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task FilterActors_ByName_ReturnsFilteredResults()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        SetAuthorizationHeader(token);

        // Create a test actor with a unique name
        var uniqueName = $"Unique Actor {Guid.NewGuid()}";
        var newActor = new CreateActorDto
        {
            Name = uniqueName,
            Rank = 6666,
            ImageUrl = "https://example.com/filter.jpg",
            ProfileUrl = "https://www.imdb.com/name/filter/",
            KnownFor = new List<string> { "Movie 1" },
            Bio = "For filtering test"
        };

        await _client.PostAsJsonAsync("/api/actors", newActor);

        // Act
        var response = await _client.GetAsync($"/api/actors?name={Uri.EscapeDataString(uniqueName)}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<ActorSummaryDto>>();
        result.Should().NotBeNull();
        result!.Data.Should().Contain(a => a.Name == uniqueName);
    }

    [Fact]
    public async Task GetActors_WithPagination_ReturnsCorrectPage()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        SetAuthorizationHeader(token);

        // Act
        var page1Response = await _client.GetAsync("/api/actors?page=1&pageSize=3");
        var page2Response = await _client.GetAsync("/api/actors?page=2&pageSize=3");

        // Assert
        page1Response.StatusCode.Should().Be(HttpStatusCode.OK);
        page2Response.StatusCode.Should().Be(HttpStatusCode.OK);

        var page1 = await page1Response.Content.ReadFromJsonAsync<PaginatedResponse<ActorSummaryDto>>();
        var page2 = await page2Response.Content.ReadFromJsonAsync<PaginatedResponse<ActorSummaryDto>>();

        page1.Should().NotBeNull();
        page2.Should().NotBeNull();
        page1!.Page.Should().Be(1);
        page2!.Page.Should().Be(2);
        page1.Data.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetActors_WithInvalidPageNumber_ReturnsBadRequest()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        SetAuthorizationHeader(token);

        // Act
        var response = await _client.GetAsync("/api/actors?page=0&pageSize=10");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetActors_WithExcessivePageSize_ReturnsBadRequest()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        SetAuthorizationHeader(token);

        // Act
        var response = await _client.GetAsync("/api/actors?page=1&pageSize=999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}

