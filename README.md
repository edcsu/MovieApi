# Movies API

A REST API for managing movies and ratings, built with .NET 10 minimal APIs, Dapper and PostgreSQL.

## Projects

| Project | What it holds |
| --- | --- |
| `Movie.Api` | Endpoints, auth, versioning and API docs |
| `Movies.Application` | Services, repositories, validation and database setup |
| `Movies.Contracts` | Request and response types |
| `Movies.Api.Sdk` | Refit client for the v1 API |
| `Movies.Api.Sdk.Consumer` | Sample console app that uses the SDK |

## Getting started

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and Docker.

```bash
# start PostgreSQL on port 5499
docker compose -f Movies.Application/compose.yaml up -d

# run the API (ApiKey can be any secret value you choose)
ApiKey=local-dev-key dotnet run --project Movie.Api --launch-profile http
```

The API runs at `http://localhost:5255`. Tables are created on startup.

- API docs (Scalar): `http://localhost:5255/scalar`
- OpenAPI specs: `/openapi/v1.json` and `/openapi/v2.json`

## Configuration

| Setting | Purpose |
| --- | --- |
| `ConnectionStrings:DefaultConnection` | PostgreSQL connection |
| `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience` | Used to check login tokens |
| `ApiKey` | Value expected in the `x-api-key` header |

The values in the `appsettings` files are for local development only. In other environments, set your own through environment variables, such as `Jwt__Key`.

## Versioning

The version is read from the `Accept` header. Without it, you get 1.0.

```http
Accept: application/json;api-version=2.0
```

`/api/v2/...` routes always need this header.

## Endpoints

Replace `{v}` with `v1` or `v2`.

| Method | Route | What it does | v1 auth | v2 auth |
| --- | --- | --- | --- | --- |
| GET | `/api/{v}/movies` | List movies | None | None |
| GET | `/api/{v}/movies/{idOrSlug}` | Get one movie | None | None |
| POST | `/api/{v}/movies` | Create a movie | Trusted token | API key |
| PUT | `/api/{v}/movies/{id}` | Update a movie | Trusted token | API key |
| DELETE | `/api/{v}/movies/{id}` | Delete a movie | Admin token or API key | API key |
| PUT | `/api/{v}/movies/{id}/ratings` | Rate a movie | Token | Token |
| DELETE | `/api/{v}/movies/{id}/ratings` | Remove your rating | Token | Token |
| GET | `/api/{v}/ratings/me` | List your ratings | Token | Token |

### Tokens

Send `Authorization: Bearer <token>`. This repo doesn't issue tokens, so you need your own issuer that signs with the `Jwt` settings.

- Every token needs a `userid` claim (a GUID) to use ratings.
- A trusted token has `trusted_member: true` or `admin: true`.
- An admin token has `admin: true`.

### Listing movies

```http
GET /api/v1/movies?title=matrix&year=1999&sortBy=-yearofrelease&page=1&pageSize=10
```

- `sortBy` takes `title` or `yearofrelease`. Add `-` in front to sort descending.
- `pageSize` can be 1 to 25. The default is 10.

### Request bodies

Create or update a movie:

```json
{ "title": "The Matrix", "yearOfRelease": 1999, "genres": ["Action", "Sci-Fi"] }
```

Rate a movie, from 1 to 5:

```json
{ "rating": 5 }
```

## SDK sample

`Movies.Api.Sdk.Consumer` expects the API at `https://localhost:5001` and a token service at `https://localhost:5003`. The token service isn't part of this repo.

## Docker

Build the API image from the repo root:

```bash
docker build -f Movie.Api/Dockerfile -t movies-api .
```
