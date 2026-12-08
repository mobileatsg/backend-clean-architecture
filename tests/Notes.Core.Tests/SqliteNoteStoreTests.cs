using Notes.Core.Domain;
using Xunit;
using Notes.Core.Infrastructure;
using Notes.Core.Services;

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
        }
        finally
        {
            TryDelete(path);
        }
    }

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch (IOException)
        {
        }
    }
}
