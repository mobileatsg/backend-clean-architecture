using Notes.Core.Abstractions;
using Notes.Core.Domain;
using Notes.Core.Services;
using Xunit;

namespace Notes.Core.Tests;

public sealed class NoteServiceTests
{
    [Fact]
    public async Task Add_stores_a_note_and_list_returns_it()
    {
        var store = new MemoryNoteStore();
        var service = new NoteService(store);

        var added = await service.AddAsync("Hello", "Body", CancellationToken.None);
        var listed = await service.ListAsync(CancellationToken.None);

        Assert.Equal("Hello", added.Title);
        Assert.False(added.Published);
        Assert.Contains(listed, note => note.Id == added.Id);
    }

    [Fact]
    public async Task Add_trims_title_and_normalizes_null_body()
    {
        var store = new MemoryNoteStore();
        var service = new NoteService(store);

        var added = await service.AddAsync("  Hello  ", null!, CancellationToken.None);

        Assert.Equal("Hello", added.Title);
        Assert.Equal("", added.Body);
    }

    [Fact]
    public async Task Add_rejects_a_blank_title_without_writing()
    {
        var store = new MemoryNoteStore();
        var service = new NoteService(store);

        await Assert.ThrowsAsync<ArgumentException>(() => service.AddAsync("  ", "Body", CancellationToken.None));
        Assert.Empty(await service.ListAsync(CancellationToken.None));
    }

    private sealed class MemoryNoteStore : INoteStore
    {
        private readonly List<Note> _notes = [];

        public Task AddAsync(Note note, CancellationToken cancellationToken)
        {
            _notes.Add(note);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<Note>> ListAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<Note>>(_notes.ToList());
        }

        public Task<IReadOnlyList<Note>> ListUnpublishedAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<Note>>(_notes.Where(note => !note.Published).ToList());
        }

        public Task MarkPublishedAsync(Guid id, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
