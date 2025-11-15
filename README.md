# Movies Site Scraper API

A RESTful API built with ASP.NET Core that scrapes top actors data from IMDb and provides full CRUD operations with JWT authentication and pagination.

## Features

- Complete CRUD operations for actors
- JWT Bearer token authentication
- Web scraping from IMDb using HtmlAgilityPack
- Pagination and filtering support
- In-memory database with Entity Framework Core
- Input validation with FluentValidation
- Swagger/OpenAPI documentation
- Global exception handling

## Prerequisites

- .NET 8.0 SDK

## Installation

Clone the repository:

```bash
git clone https://github.com/hagaryul/movies-site-scraper.git
cd movies-site-scraper
```

Restore dependencies:

```bash
dotnet restore
```

Run the application:

```bash
dotnet run
```

Access the API at `https://localhost:5201/swagger`

## Authentication

All actor endpoints require authentication.

### Get Access Token

**Endpoint:** `POST /api/auth/token`

**Request:**

```json
{
  "grantType": "client_credentials",
  "clientId": "SplitJobAssignment",
  "clientSecret": "kH1kyMSO32BZ1qkUS1TtaHJz4XnzPVQdN9KC0BinCCfRpaZCjW"
}
```

**Response:**

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "tokenType": "Bearer",
  "expiresIn": 3600
}
```

### Using the Token

**Swagger UI:** Click Authorize, paste your token, and click Authorize.

## API Endpoints

| Method | Endpoint           | Description      | Auth Required |
| ------ | ------------------ | ---------------- | ------------- |
| POST   | `/api/auth/token`  | Get access token | No            |
| GET    | `/api/actors`      | List all actors  | Yes           |
| GET    | `/api/actors/{id}` | Get actor by ID  | Yes           |
| POST   | `/api/actors`      | Create new actor | Yes           |
| PUT    | `/api/actors/{id}` | Update actor     | Yes           |
| DELETE | `/api/actors/{id}` | Delete actor     | Yes           |

## Usage Examples

### List Actors

```bash
GET /api/actors?page=1&pageSize=10&name=robert&rankFrom=1&rankTo=50
```

**Query Parameters:**

- `page` - Page number (default: 1)
- `pageSize` - Items per page (default: 10, max: 100)
- `name` - Filter by name (partial match)
- `rankFrom` - Minimum rank
- `rankTo` - Maximum rank

**Response:**

```json
{
  "data": [
    {
      "id": 1,
      "name": "Robert Downey Jr."
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 1,
  "totalPages": 1,
  "hasPrevious": false,
  "hasNext": false
}
```

### Get Actor Details

```bash
GET /api/actors/1
```

**Response:**

```json
{
  "id": 1,
  "name": "Robert Downey Jr.",
  "rank": 1,
  "imageUrl": "https://m.media-amazon.com/images/...",
  "profileUrl": "https://www.imdb.com/name/nm0000375/",
  "knownFor": ["Iron Man", "Avengers: Endgame", "Sherlock Holmes"],
  "bio": "Robert John Downey Jr. is an American actor and producer.",
  "source": "IMDb"
}
```

### Create Actor

```bash
POST /api/actors
Content-Type: application/json
Authorization: Bearer YOUR_TOKEN

{
  "name": "Ryan Gosling",
  "rank": 101,
  "imageUrl": "https://example.com/image.jpg",
  "profileUrl": "https://www.imdb.com/name/nm0331516/",
  "knownFor": ["La La Land", "Drive"],
  "bio": "Ryan Thomas Gosling is a Canadian actor."
}
```

### Update Actor

```bash
PUT /api/actors/101
Content-Type: application/json
Authorization: Bearer YOUR_TOKEN

{
  "name": "Ryan Gosling Updated",
  "bio": "Updated biography"
}
```

### Delete Actor

```bash
DELETE /api/actors/101
Authorization: Bearer YOUR_TOKEN
```

## Project Structure

```
movies-site-scraper/
├── Controllers/          API endpoints
├── Models/
│   ├── Domain/          Database entities
│   ├── DTOs/            Data transfer objects
│   └── Requests/        Request models
├── Services/
│   ├── Interfaces/      Service contracts
│   └── Implementations/ Business logic and scraping
├── Data/                DbContext and database seeding
├── Validators/          FluentValidation rules
├── Middleware/          Exception handling
└── Program.cs           Application configuration
```

## Technology Stack

- **Framework:** ASP.NET Core 8.0
- **Database:** Entity Framework Core (In-Memory)
- **Web Scraping:** HtmlAgilityPack
- **Authentication:** JWT Bearer Tokens
- **Validation:** FluentValidation
- **Documentation:** Swagger/OpenAPI
- **Language:** C# 12

## Configuration

Edit `appsettings.json` to customize settings:

```json
{
  "JwtSettings": {
    "ExpirationMinutes": 60
  },
  "ScraperSettings": {
    "ImdbListUrl": "https://www.imdb.com/list/ls054840033/"
  },
  "PaginationSettings": {
    "DefaultPageSize": 10,
    "MaxPageSize": 100
  }
}
```

## Testing

Look at TESTING.md file.

## Architecture

The application follows Clean Architecture principles with clear separation of concerns:

- **Controllers** - Handle HTTP requests and responses
- **Services** - Contain business logic
- **Data Layer** - Manage database operations
- **Models** - Define data structures

**Design Patterns:**

- Repository Pattern
- Service Layer Pattern
- Strategy Pattern (for multiple scraper providers)
- Dependency Injection
- DTO Pattern

## Error Responses

All errors follow a consistent format:

```json
{
  "error": "ErrorType",
  "message": "Human-readable message",
  "timestamp": "2025-11-15T10:30:00Z",
  "path": "/api/actors/1"
}
```
