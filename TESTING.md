# API Testing Guide

## Automated Testing with xUnit

### Running All Tests

```bash
cd /yourfolder/movies-site-scraper
dotnet test
```

### Running Tests with Detailed Output

```bash
dotnet test --verbosity detailed
```

### Running Specific Test Classes

```bash
# Run only authentication tests
dotnet test --filter "FullyQualifiedName~AuthenticationIntegrationTests"

# Run only actors controller tests
dotnet test --filter "FullyQualifiedName~ActorsControllerIntegrationTests"
```

### Test Structure

The test suite includes comprehensive integration tests:

**Authentication Tests** (`AuthenticationIntegrationTests.cs`):

- ✓ Valid credentials return access token
- ✓ Invalid client ID returns unauthorized
- ✓ Invalid client secret returns unauthorized
- ✓ Invalid grant type returns bad request
- ✓ Accessing endpoints without token returns unauthorized
- ✓ Accessing endpoints with valid token succeeds

**Actors Controller Tests** (`ActorsControllerIntegrationTests.cs`):

- ✓ Get actors with valid token returns paginated list
- ✓ Get actors without token returns unauthorized
- ✓ Get actor by ID with valid ID returns details
- ✓ Get actor by ID with invalid ID returns not found
- ✓ Create actor with valid data returns created actor
- ✓ Create actor with missing fields returns bad request
- ✓ Update actor with valid data returns updated actor
- ✓ Update actor with invalid ID returns not found
- ✓ Delete actor with valid ID returns no content
- ✓ Delete actor with invalid ID returns not found
- ✓ Filter actors by name returns filtered results
- ✓ Pagination works correctly
- ✓ Invalid page number returns bad request
- ✓ Excessive page size returns bad request

## Manual Testing via Swagger UI

1. **Start the API**:

   ```bash
   cd /yourfolder/movies-site-scraper
   dotnet run
   ```

2. **Open Swagger UI**: Navigate to `https://localhost:5000/swagger` in your browser

3. **Get Authentication Token**:

   - Find the `POST /api/auth/token` endpoint
   - Click "Try it out"
   - Use this request body(for testing):
     ```json
     {
       "grantType": "client_credentials",
       "clientId": "SplitJobAssignment",
       "clientSecret": "kH1kyMSO32BZ1qkUS1TtaHJz4XnzPVQdN9KC0BinCCfRpaZCjW"
     }
     ```
   - Click "Execute"
   - Copy the `accessToken` from the response

4. **Authorize Swagger**:

   - Click the "Authorize" button at the top of Swagger UI
   - ⁠Enter: ⁠ YOUR_ACCESS_TOKEN ⁠
   - Click "Authorize" and then "Close"

5. **Test All Endpoints**:
   - Now all endpoints are unlocked
   - Try each endpoint using the "Try it out" button

This script will:

- Get an authentication token
- Test GET all actors (paginated)
- Test GET actor by ID
- Test POST create actor
- Test PUT update actor
- Test filtering by name
- Test DELETE actor

## Test Coverage Summary

The xUnit test suite provides comprehensive coverage with **20 integration tests**:

- **6 Authentication Tests**: Token generation, authorization, and error handling
- **14 Actors CRUD Tests**: Full coverage of create, read, update, delete operations with success and error scenarios

All tests use a real in-memory database and test the complete request/response cycle including:

- JWT authentication and authorization
- Input validation using FluentValidation
- Database operations via Entity Framework Core
- Exception handling middleware
- HTTP status codes and response formats

## Example API Responses

### GET /api/actors (List)

```json
{
  "data": [
    {
      "id": 1,
      "name": "Robert Downey Jr."
    },
    {
      "id": 2,
      "name": "Tom Cruise"
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 25,
  "totalPages": 3,
  "hasPrevious": false,
  "hasNext": true
}
```

### GET /api/actors/{id} (Details)

```json
{
  "id": 1,
  "name": "Robert Downey Jr.",
  "rank": 1,
  "imageUrl": "https://m.media-amazon.com/images/...",
  "profileUrl": "https://www.imdb.com/name/nm0000375/",
  "knownFor": ["Iron Man", "Avengers: Endgame", "Sherlock Holmes"],
  "bio": "Robert John Downey Jr. is an American actor...",
  "source": "IMDb"
}
```

### POST /api/auth/token (Success)

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "tokenType": "Bearer",
  "expiresIn": 3600
}
```

### Error Response

```json
{
  "error": "NotFound",
  "message": "Actor with ID 999 not found"
}
```
