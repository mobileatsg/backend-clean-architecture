using Notes.Core.Abstractions;
using Notes.Core.Domain;

namespace Notes.Core.Services;

public sealed class NoteService : INoteService
{
    private readonly INoteStore _store;

    public NoteService(INoteStore store)
    {
        _store = store;
    }

    public async Task<Note> AddAsync(string title, string body, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title is required.", nameof(title));
        }

        var note = new Note
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Body = body ?? "",
            Published = false
        };
        await _store.AddAsync(note, cancellationToken);
        return note;
    }

    public Task<IReadOnlyList<Note>> ListAsync(CancellationToken cancellationToken)
    {
        return _store.ListAsync(cancellationToken);
    }
}
