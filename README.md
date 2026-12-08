# backend-clean-architecture

A teaching sample for a .NET backend split by Clean Architecture boundaries. It is not a product.

The sample domain is a note. There is no external database server and no secrets.

## Patterns

| Pattern | Where |
|---|---|
| Clean Architecture | `Notes.Core` holds the domain, abstractions, and use cases with no database driver dependency. `Notes.Infrastructure` implements persistence. `Notes.Api` and `Notes.Worker` are thin hosts. |
| Repository | `INoteStore` is the only way to read and write notes. `SqliteNoteStore` in `Notes.Infrastructure` is the implementation. |
| Dependency Inversion | `Notes.Api` depends on `INoteService`; `Notes.Worker` depends on `INoteSync`. Neither host touches SQLite directly, and `Notes.Core` does not reference `Notes.Infrastructure`. |

One bad worker tick is logged with its exception, then the worker waits with exponential backoff (capped at 5 minutes) and continues.

## Layout

```text
src/Notes.Core            domain model, abstractions (INoteStore, INoteService, INoteSync), use cases
src/Notes.Infrastructure  SQLite repository (SqliteNoteStore)
src/Notes.Api             HTTP host only: GET /health, GET and POST /api/v1/notes
src/Notes.Worker          background sync loop and retry/backoff helper
tests/Notes.Core.Tests    unit tests for NoteService, SqliteNoteStore, and WorkerStep
tests/Notes.Api.Tests     HTTP integration tests (WebApplicationFactory) and architecture boundary tests
```

`Notes.Core` has no reference to `Notes.Infrastructure`, `Notes.Api`, or `Notes.Worker`. `Notes.Api` and `Notes.Worker` do not reference each other. These boundaries are verified in `ArchitectureTests`.

## Prerequisites

* [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

## Build & Test

On macOS / Linux:

```bash
./smoke.sh
```

Or cross-platform (including Windows):

```bash
dotnet build BackendCleanArchitecture.slnx -c Release
dotnet test BackendCleanArchitecture.slnx -c Release --no-build
```

## Try It Locally

Run both hosts from the **repository root** so they share the same `notes.db` file (configured as `Data Source=notes.db` in `appsettings.json`):

1. Start the API (`http://localhost:5080`):

```bash
dotnet run --project src/Notes.Api
```

2. Create a note and list notes:

```bash
curl -s -X POST http://localhost:5080/api/v1/notes \
  -H "Content-Type: application/json" \
  -d '{"title":"Hello","body":"Clean Architecture"}'

curl -s http://localhost:5080/api/v1/notes
```

The new note starts with `"published": false`.

3. In a second terminal (also from the repo root), start the background worker:

```bash
dotnet run --project src/Notes.Worker
```

Run `curl -s http://localhost:5080/api/v1/notes` again and `"published"` will be `true`.
