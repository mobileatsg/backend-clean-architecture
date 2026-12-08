using Microsoft.Data.Sqlite;
using Notes.Core.Abstractions;
using Notes.Core.Domain;

namespace Notes.Infrastructure;

public sealed class SqliteNoteStore : INoteStore
{
    private readonly string _connectionString;

    public SqliteNoteStore(string connectionString)
    {
        _connectionString = connectionString;
        EnsureSchema();
    }

    public async Task AddAsync(Note note, CancellationToken cancellationToken)
    {
        await using var connection = await OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO notes (id, title, body, published)
            VALUES ($id, $title, $body, $published)
            """;
        command.Parameters.AddWithValue("$id", note.Id.ToString());
        command.Parameters.AddWithValue("$title", note.Title);
        command.Parameters.AddWithValue("$body", note.Body);
        command.Parameters.AddWithValue("$published", note.Published ? 1 : 0);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public Task<IReadOnlyList<Note>> ListAsync(CancellationToken cancellationToken)
    {
        return QueryAsync("SELECT id, title, body, published FROM notes ORDER BY title", cancellationToken);
    }

    public Task<IReadOnlyList<Note>> ListUnpublishedAsync(CancellationToken cancellationToken)
    {
        return QueryAsync(
            "SELECT id, title, body, published FROM notes WHERE published = 0 ORDER BY title",
            cancellationToken);
    }

    public async Task MarkPublishedAsync(Guid id, CancellationToken cancellationToken)
    {
        await using var connection = await OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "UPDATE notes SET published = 1 WHERE id = $id";
        command.Parameters.AddWithValue("$id", id.ToString());
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<Note>> QueryAsync(string sql, CancellationToken cancellationToken)
    {
        await using var connection = await OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        var notes = new List<Note>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            notes.Add(new Note
            {
                Id = Guid.Parse(reader.GetString(0)),
                Title = reader.GetString(1),
                Body = reader.GetString(2),
                Published = reader.GetInt32(3) == 1
            });
        }
        return notes;
    }

    private async Task<SqliteConnection> OpenAsync(CancellationToken cancellationToken)
    {
        var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var pragma = connection.CreateCommand();
        pragma.CommandText = "PRAGMA busy_timeout = 5000;";
        await pragma.ExecuteNonQueryAsync(cancellationToken);
        return connection;
    }

    private void EnsureSchema()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            PRAGMA journal_mode = WAL;
            PRAGMA busy_timeout = 5000;
            CREATE TABLE IF NOT EXISTS notes (
                id TEXT PRIMARY KEY,
                title TEXT NOT NULL,
                body TEXT NOT NULL,
                published INTEGER NOT NULL
            );
            """;
        command.ExecuteNonQuery();
    }
}
