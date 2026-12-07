# Perfume Catalog API

REST API for a perfume catalog, built with ASP.NET Core (.NET 10) using Clean Architecture,
EF Core + PostgreSQL, MediatR, FluentValidation and LanguageExt.

## Theme and role mapping

**Theme:** perfume catalog. Each perfume is described by its olfactory notes (bergamot, vanilla, sandalwood…),
details such as concentration and volume, and photos of the bottle.

| Role from the requirements | Entity in this project | Table | Notes |
|---|---|---|---|
| Main entity | `Perfume` | `perfumes` | `Title` is unique |
| Group entity | `Note` (olfactory note) | `notes` | `Name` is unique |
| Link entity | `PerfumeNote` | `perfume_notes` | composite key (`perfume_id`, `note_id`) |
| Attachment entity | `Photo` | `photos` | file stored at `{perfumeId}/{photoId}{extension}` |
| Attributes value object | `PerfumeDetails` | `perfumes.details` (`jsonb`) | `Concentration`, `VolumeMl`, `ReleaseYear`, `Longevity` |

Error mapping: `AlreadyExists` → 409, `NotFound` / `NotesNotFound` (GroupsNotFound) → 404,
`Unhandled` → 500, validation failure → 400 (`ValidationProblemDetails`).

## Endpoints

| Method | Route | Description |
|---|---|---|
| POST | `/notes` | Create a note |
| GET | `/notes/{id}` | Get a note by id |
| GET | `/notes` | List notes |
| GET | `/perfumes` | List perfumes with their notes |
| GET | `/perfumes/{id}` | Get a perfume by id |
| POST | `/perfumes` | Create a perfume with note ids and optional details (sends a notification) |
| PUT | `/perfumes` | Update a perfume and re-sync its notes (one DB transaction) |
| DELETE | `/perfumes/{id}` | Delete a perfume (links and photos are removed by cascade) |
| POST | `/perfumes/{id}/images` | Upload a photo (`multipart/form-data`, field `file`) |

## Project structure

```
src/
  Domain/            entities, strongly-typed ids, value objects
  Application/       commands, handlers, validators, pipeline behaviour, interfaces, errors
  Infrastructure/    DbContext, configurations, migrations, repositories, service stubs
  Api/               controllers, DTOs, filters, error mapping, composition root
tests/
  Api.Tests.Integration/   integration tests
  Tests.Common/            WebApplicationFactory, base test class, test doubles
  Tests.Data/              test data factories
```

## Requirements

- .NET 10 SDK
- Docker (Docker Desktop on Windows/macOS)

## Running the API locally

1. Start PostgreSQL:
   ```bash
   docker compose up -d
   ```
2. Run the API (migrations are applied automatically on startup):
   ```bash
   dotnet run --project src/Api --launch-profile http
   ```
3. Open the API reference (Scalar): http://localhost:5080/scalar/v1
   (OpenAPI document: http://localhost:5080/openapi/v1.json)

The connection string is in `src/Api/appsettings.json` (`ConnectionStrings:DefaultConnection`).
Uploaded files are stored in the `uploads` folder (`FileStorage:RootPath`).

## Running the tests

Docker must be running. The tests start their own PostgreSQL container with Testcontainers,
so no local database is needed:

```bash
dotnet test
```

## Migrations

Migrations live in `src/Infrastructure/Persistence/Migrations`. To add a new one:

```bash
dotnet tool restore
dotnet ef migrations add <Name> --project src/Infrastructure --startup-project src/Api --output-dir Persistence/Migrations
```
