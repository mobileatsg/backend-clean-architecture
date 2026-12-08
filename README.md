# backend-clean-architecture

A teaching sample for a backend split into three projects. It is not a product.

The sample domain is a note. There is no real database server and no secret.

## Patterns

| Pattern | Where |
|---|---|
| Clean Architecture | `Notes.Api` and `Notes.Worker` are thin hosts. `Notes.Core` holds the note rules and the database. |
| Repository | `INoteStore` is the only way to read and write notes. `SqliteNoteStore` is the implementation. |
| Dependency Inversion | Both hosts depend on `INoteStore` and `INoteSync`. They do not open SQLite themselves. |

One bad worker tick is logged, then the worker waits and continues. The wait grows after each failure and is capped.

## Layout

```text
src/Notes.Core      domain, repository, sync use case
src/Notes.Api       HTTP only. GET /health, GET and POST /api/v1/notes
src/Notes.Worker    background loop only
tests/Notes.Core.Tests
```

`Notes.Api` does not reference `Notes.Worker`. `Notes.Worker` does not reference `Notes.Api`.

## Run

```bash
./smoke.sh
```

That builds the solution and runs the unit tests. The tests cover the note service, the SQLite repository, and the worker step after a success and after a thrown tick.

There is no coverage percentage gate.

The API listens on `http://localhost:5080` when you run it directly:

```bash
dotnet run --project src/Notes.Api
```

The connection string is `Data Source=notes.db`.
