using Notes.Core.Abstractions;

namespace Notes.Core.Services;

public sealed class NoteSync : INoteSync
{
    private readonly INoteStore _store;

    public NoteSync(INoteStore store)
    {
        _store = store;
    }

    public async Task RunOnceAsync(CancellationToken cancellationToken)
    {
        var pending = await _store.ListUnpublishedAsync(cancellationToken);
        foreach (var note in pending)
        {
            await _store.MarkPublishedAsync(note.Id, cancellationToken);
        }
    }
}
