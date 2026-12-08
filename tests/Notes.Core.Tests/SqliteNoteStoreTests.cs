using Notes.Core.Domain;
using Notes.Core.Services;
using Notes.Infrastructure;
using Xunit;

namespace Notes.Core.Tests;

public sealed class SqliteNoteStoreTests
{
    [Fact]
    public async Task Sync_marks_unpublished_notes()
    {
        var path = Path.Combine(Path.GetTempPath(), $"notes-sample-{Guid.NewGuid():N}.db");
        try
        {
            var store = new SqliteNoteStore($"Data Source={path}");
            var id = Guid.NewGuid();
            await store.AddAsync(new Note { Id = id, Title = "One", Body = "Text", Published = false }, CancellationToken.None);

            await new NoteSync(store).RunOnceAsync(CancellationToken.None);

            var notes = await store.ListAsync(CancellationToken.None);
            Assert.True(Assert.Single(notes).Published);
            Assert.Empty(await store.ListUnpublishedAsync(CancellationToken.None));
        }
        finally
        {
            TryDelete(path);
        }
    }

    [Fact]
    public async Task ListUnpublished_excludes_published_notes_and_orders_by_title()
    {
        var path = Path.Combine(Path.GetTempPath(), $"notes-sample-{Guid.NewGuid():N}.db");
        try
        {
            var store = new SqliteNoteStore($"Data Source={path}");
            await store.AddAsync(new Note { Id = Guid.NewGuid(), Title = "Bravo", Body = "", Published = false }, CancellationToken.None);
            await store.AddAsync(new Note { Id = Guid.NewGuid(), Title = "Alpha", Body = "", Published = false }, CancellationToken.None);
            await store.AddAsync(new Note { Id = Guid.NewGuid(), Title = "Done", Body = "", Published = true }, CancellationToken.None);

            var pending = await store.ListUnpublishedAsync(CancellationToken.None);

            Assert.Equal(["Alpha", "Bravo"], pending.Select(note => note.Title).ToArray());
        }
        finally
        {
            TryDelete(path);
        }
    }

    private static void TryDelete(string path)
    {
        foreach (var suffix in new[] { "", "-wal", "-shm" })
        {
            try
            {
                var candidate = path + suffix;
                if (File.Exists(candidate))
                {
                    File.Delete(candidate);
                }
            }
            catch (IOException)
            {
            }
        }
    }
}
